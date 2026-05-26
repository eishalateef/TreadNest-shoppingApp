using GMap.NET.WindowsForms;
using GMap.NET.MapProviders;
using GMap.NET;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using GMap.NET.WindowsForms.Markers;

namespace APPROJECT
{
    public partial class StoreLocator : Form
    {
        private Panel mapPanel;
        private FlowLayoutPanel cityListPanel;
        private GMapControl gMapControl;
        private GMapOverlay markersOverlay;

        public StoreLocator()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
            CreatePanels();
        }

        private void CreatePanels()
        {
            // Map panel
            mapPanel = new Panel
            {
                Size = new Size(650, 720),
                Location = new Point(150, 112),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(mapPanel);

            // City list panel
            cityListPanel = new FlowLayoutPanel
            {
                Size = new Size(150, 720),
                Location = new Point(0, 112),
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            this.Controls.Add(cityListPanel);
        }

        public void InitializeMap(GMapProvider mapProvider, PointLatLng initialPosition, int zoom, int minZoom, int maxZoom, List<(PointLatLng coordinates, string toolTip)> locations)
        {
            if (gMapControl == null)
            {
                gMapControl = new GMapControl
                {
                    Dock = DockStyle.Fill,
                    MapProvider = mapProvider,
                    Position = initialPosition,
                    Zoom = zoom,
                    MinZoom = minZoom,
                    MaxZoom = maxZoom
                };

                GMaps.Instance.Mode = AccessMode.ServerOnly;

                markersOverlay = new GMapOverlay("markers");

                foreach (var location in locations)
                {
                    var marker = new GMarkerGoogle(location.coordinates, GMarkerGoogleType.green)
                    {
                        ToolTipText = location.toolTip
                    };
                    markersOverlay.Markers.Add(marker);
                }

                gMapControl.Overlays.Add(markersOverlay);
                mapPanel.Controls.Add(gMapControl);
            }
            else
            {
                gMapControl.Position = initialPosition;
                markersOverlay.Markers.Clear();

                foreach (var location in locations)
                {
                    var marker = new GMarkerGoogle(location.coordinates, GMarkerGoogleType.green)
                    {
                        ToolTipText = location.toolTip
                    };
                    markersOverlay.Markers.Add(marker);
                }

                gMapControl.Refresh();
            }
        }

        private void AddCityButton(string cityName, PointLatLng cityCoordinates)
        {
            Button cityButton = new Button
            {
                Text = cityName,
                Size = new Size(140, 30),
                Margin = new Padding(5)
            };

            // Use an async lambda for the Click event
            cityButton.Click += async (sender, e) =>
            {
                // Initialize the map
                InitializeMap(GoogleMapProvider.Instance, cityCoordinates, 10, 2, 18, new List<(PointLatLng, string)>
        {
            (cityCoordinates, cityName)
        });

                // Fetch store details asynchronously
                string details = await GetStoreDetailsAsync(cityName);

                // Display the result in a MessageBox
                MessageBox.Show(details);
            };

            // Add the button to the panel
            cityListPanel.Controls.Add(cityButton);
        }


        private async Task<List<(string cityName, PointLatLng cityCoordinates)>> GetCitiesFromDatabaseAsync()
        {
            var cities = new List<(string, PointLatLng)>();
            string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT LocationName, LocationLatitude, LocationLongitude FROM StoreLocations";
                    SqlCommand command = new SqlCommand(query, connection);

                    await connection.OpenAsync();
                    SqlDataReader reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        string cityName = reader.GetString(0);
                        double latitude = Convert.ToDouble(reader["LocationLatitude"]);
                        double longitude = Convert.ToDouble(reader["LocationLongitude"]);

                        cities.Add((cityName, new PointLatLng(latitude, longitude)));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching cities: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return cities;
        }

        private async void StoreLocator_Load(object sender, EventArgs e)
        {
            var cities = await GetCitiesFromDatabaseAsync();

            foreach (var city in cities)
            {
                AddCityButton(city.cityName, city.cityCoordinates);
              
            }

            if (cities.Count > 0)
            {
                InitializeMap(GoogleMapProvider.Instance, cities[0].cityCoordinates, 10, 2, 18, new List<(PointLatLng, string)>
                {
                    (cities[0].cityCoordinates, cities[0].cityName)
                });
            }
        }

        private async Task<string> GetStoreDetailsAsync(string locationName)
        {
            string details = "";
            string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                    SELECT L.LocationAddress, L.LocationPhone, L.LocationEmail, T.DayOfWeek, T.OpeningTime, T.ClosingTime
                    FROM StoreLocations L
                    LEFT JOIN StoreTimings T ON L.LocationId = T.LocationId
                    WHERE L.LocationName = @LocationName
                    ORDER BY T.DayOfWeek";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@LocationName", locationName);

                    await connection.OpenAsync();
                    SqlDataReader reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        string address = reader.GetString(0);
                        string phone = reader.GetString(1);
                        string email = reader.GetString(2);
                        string dayOfWeek = reader.IsDBNull(3) ? "N/A" : reader.GetString(3);
                        TimeSpan openingTime = reader.IsDBNull(4) ? TimeSpan.Zero : reader.GetTimeSpan(4);
                        TimeSpan closingTime = reader.IsDBNull(5) ? TimeSpan.Zero : reader.GetTimeSpan(5);

                        if (string.IsNullOrEmpty(details))
                        {
                            details = $"Address: {address}\nPhone: {phone}\nEmail: {email}\n\nTimings:\n";
                        }
                        details += $"{dayOfWeek}: {openingTime:hh\\:mm} - {closingTime:hh\\:mm}\n";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching store details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return string.IsNullOrEmpty(details) ? "No details available." : details;
        }




        // Additional methods (e.g., Paint events and dialog actions) remain unchanged
        private void pannelFooter_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.DrawLine(Pens.Black, 0, 3, this.ClientSize.Width, 3); // Draw a horizontal line
        }

        private void pannelHeader_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.DrawLine(Pens.Black, 0, 60, this.ClientSize.Width, 60); // Draw a horizontal line
            g.DrawLine(Pens.Black, 0, 100, this.ClientSize.Width, 100); // Draw another horizontal line
        }

        private void lbContactUS_Click(object sender, EventArgs e)
        {
            ContactUs cu = new ContactUs();
            cu.ShowDialog();
        }

        private void lbReturnExchangePolicy_Click(object sender, EventArgs e)
        {
            ReturnExchangePolicy rep = new ReturnExchangePolicy();
            rep.ShowDialog();
        }

        private void lbStoreLocator_Click(object sender, EventArgs e)
        {
            StoreLocator sl = new StoreLocator();
            sl.ShowDialog();
        }

        private void lbAboutUS_Click(object sender, EventArgs e)
        {
            AboutUs au = new AboutUs();
            au.ShowDialog();
        }

        private void lbPrivacyPolicy_Click(object sender, EventArgs e)
        {
            PrivacyPolicy pp = new PrivacyPolicy();
            pp.ShowDialog();
        }

        private void lbTermsConditions_Click(object sender, EventArgs e)
        {
            TermsConditions tc = new TermsConditions();
            tc.ShowDialog();
        }

        private void pbUser_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            l.ShowDialog();
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            HomePage h = new HomePage();
            h.ShowDialog();
        }

        private void pbTrolley_Click(object sender, EventArgs e)
        {
            int loggedInUserId = UserSession.LoggedInUserId;
            if (loggedInUserId == 0)
            {
                MessageBox.Show("Please sign in to continue.", "Sign In Required", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }

            Cart c = new Cart();
            c.ShowDialog();
        }

        private void pbSearch_Click(object sender, EventArgs e)
        {
            Search s = new Search();
            s.ShowDialog();
        }

        private void lbMen_Click(object sender, EventArgs e)
        {
            Search searchForm = new Search();
            searchForm.PerformSearch("Men");
            searchForm.ShowDialog();
        }

        private void lbWomen_Click(object sender, EventArgs e)
        {

            Search searchForm = new Search();
            searchForm.PerformSearch("Women");
            searchForm.ShowDialog();
        }

        private void lbAccessories_Click(object sender, EventArgs e)
        {
            Search searchForm = new Search();
            searchForm.PerformSearch("Accessories");
            searchForm.ShowDialog();
        }



       
    }
}
