namespace NASS_BackEnd.Models
{
    public class RevokedToken
    {
        public int Id { get; set; }
        public string Jti { get; set; }
        public DateTime RevokedAt { get; set; }
    }

}
