using Microsoft.Data.SqlClient;

namespace ActorsManagement.Models
{
    public class ActorDAL
    {

        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=Artist;Integrated Security=True;Pooling=False;Encrypt=True;Trust Server Certificate=False";



        public List<Artist> GetAllArtists()
        {
            List<Artist> artists = new List<Artist>();


            SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();


            SqlCommand cmd = new SqlCommand("select * from Artist", connection);


            SqlDataReader reader = cmd.ExecuteReader();


            while (reader.Read())
            {
                Artist artist = new Artist();

                artist.ArtistId = Convert.ToInt32(reader["ArtistId"]);
                artist.Name = reader["Name"].ToString();
                artist.Email = reader["Email"].ToString();
                artist.Contact = reader["Contact"].ToString();
                artist.Date = Convert.ToDateTime(reader["Date"]);
                artists.Add(artist);

            }

            connection.Close();
            return artists;

        }



        public Artist GetArtist(int No)
        {
            Artist artists = new Artist();


            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string stringFormat = "select * from Artist where ArtistId = {0}";

            string query = string.Format(stringFormat, No);

            SqlCommand cmd = new SqlCommand(query, connection);


            SqlDataReader reader = cmd.ExecuteReader();
            Artist artist = new Artist();

            while (reader.Read())
            {

                artist.Name = reader["Artist"].ToString();
                artist.Email = reader["Email"].ToString();
                artist.Contact = reader["Contact"].ToString();
                artist.Date = Convert.ToDateTime(reader["Date"]);

            }

            return artist;

        }






        public int AddArtist(Artist artist)
        {


            SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();

            string stringFormat = "insert into Artist(Name,Email,Contact,Date) values('{0}','{1}','{2}','{3}')";

            string query = String.Format(stringFormat, artist.Name, artist.Email,artist.Contact,artist.Date);

            SqlCommand cmd = new SqlCommand(query, connection);

            int rowsAfftected = cmd.ExecuteNonQuery();

            connection.Close();
            return rowsAfftected;

        }



        public int UpdateArtist(Artist artist)
        {


            SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();

            string stringFormat = "update Artist set Name ='{0}',Email='{1}',Contact='{2}',Date='{4}' where ArtistId = {5}";

            string query = String.Format(stringFormat, artist.Name, artist.Email, artist.Contact, artist.Date,artist.ArtistId);

            SqlCommand cmd = new SqlCommand(query, connection);

            int rowsAfftected = cmd.ExecuteNonQuery();

            connection.Close();
            return rowsAfftected;

        }





        public int DeleteArtist(int ArtistId)
        {


            SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();

            string stringFormat = "delete from Artist where ArtistId = {0}";

            string query = String.Format(stringFormat, ArtistId);

            SqlCommand cmd = new SqlCommand(query, connection);

            int rowsAfftected = cmd.ExecuteNonQuery();

            connection.Close();
            return rowsAfftected;

        }



    }
}
