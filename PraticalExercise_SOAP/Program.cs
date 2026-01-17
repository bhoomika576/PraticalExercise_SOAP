using UtmServiceRefedrence;

namespace PracticalExercise_SOAP
{
    public class Program
    {
        public static async Task  Main(string[] args)
        {
            var client = new UtmServiceClient(UtmServiceClient.EndpointConfiguration.BasicHttpBinding_IUtmService);
            try
            {
                // Example: Call.GetSmartStudents
                var studentsResponse = await client.GetSmartStudentsAsync();
                Console.WriteLine($"Smart Students: {studentsResponse}");

                //var addResponse = await client.AddSmartStudentsAsync("Bhoomika", 18);
                //Console.WriteLine($"AddSmartStudent Success: {addResponse}");

                var deleteResponse = await client.RemoveSmartStudentsByIdAsync(8);
                Console.WriteLine($"DeleteSmartStudent Success: {deleteResponse}");
                var newstudentsResponse = await client.GetSmartStudentsAsync();
                Console.WriteLine($"Smart Students: {newstudentsResponse}");


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}