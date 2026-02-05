using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Student.Models
{
    public class ArtistDAL
    {

        string comnnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=Artist;Integrated Security=True;Pooling=False;Encrypt=True;Trust Server Certificate=False";

        public List<Artist> Getartists()
        {
            List<Artist> Artists = new List<Artist>();
           
            SqlConnection connection = new SqlConnection(comnnectionString);
            connection.Open();
            SqlCommand cmd = new SqlCommand("select * from Artist", connection);

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {

                Artist artist = new Artist();
                
                artist.No = Convert.ToInt32(reader["No"]);
                artist.Name = reader["Name"].ToString();
                artist.Email = reader["Email"].ToString();
                artist.Contact = reader["Contact"].ToString();

                Artists.Add(artist);
            }
            return Artists;
    }

        public Artist GetArtist(int No)
        {
            SqlConnection connection = new SqlConnection(comnnectionString);
            connection.Open();
            string query = "select * from Artist where No = {0}";
            string formatQuery = string.Format(query, No);
            SqlCommand cmd = new SqlCommand(formatQuery, connection);

            SqlDataReader reader = cmd.ExecuteReader();
            Artist art = new Artist();
            while (reader.Read())
            {
               
                art.No = Convert.ToInt32(reader["No"]);
                art.Name = reader["Name"].ToString();
                art.Email = reader["Email"].ToString();
                art.Contact = reader["Contact"].ToString();
            }
           

            return art;
        }

        

        
        public int AddArtist(Artist art)
        {
            SqlConnection connection = new SqlConnection(comnnectionString);
            connection.Open();
            string query = "insert into Artist(Name,Email,Contact) values('{0}','{1}','{2}')";
            string formatQuery = string.Format(query, art.Name, art.Email, art.Contact);
            SqlCommand cmd = new SqlCommand(formatQuery, connection);

            int rowaffct = cmd.ExecuteNonQuery();
            return rowaffct;
        }


        public int deleteArtist(int id)
        {

            SqlConnection connection = new SqlConnection(comnnectionString);
            connection.Open();
            string query = "delete from Artist where No = {0}";
            string formatQuery = string.Format(query, id);
            SqlCommand cmd = new SqlCommand(formatQuery, connection);
            int rowaff = cmd.ExecuteNonQuery();
            return rowaff;
        }

        public int UpdateArtist(Artist art)
        {
            SqlConnection connection = new SqlConnection(comnnectionString);
            connection.Open();
            string query = "update Artist set Name= '{0}',Email='{1}',Contact ='{2}' where No = {3}";
            string formatQuery = string.Format(query, art.Name, art.Email, art.Contact,art.No);
            SqlCommand cmd = new SqlCommand(formatQuery, connection);

            int rowaffct = cmd.ExecuteNonQuery();
            return rowaffct;
        }




    }
}
