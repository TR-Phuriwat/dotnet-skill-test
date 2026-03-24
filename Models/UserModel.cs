using System.Text.Json.Serialization;

public class UserModel
{
    [JsonPropertyName("id")]
    public int Id { get; set;}
    [JsonPropertyName("firstName")]
    public string FirstName { get; set;}
    [JsonPropertyName("lastName")]
    public string LastName { get; set;}
    [JsonPropertyName("address")]
    public string Address { get; set;}
    [JsonPropertyName("birthdate")]
    public DateTime BirthDate { get; set;}
    [JsonPropertyName("2")]
    public int Age { get; set;}

}