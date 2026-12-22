namespace A6
{
    public class Patient : IPerson
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Disease { get; set; }
        public bool Recovered { get; set; }

        public Patient(string firstname, string lastname, string disease, bool recovered)
        {
            Firstname = firstname;
            Lastname = lastname;
            Disease = disease;
            Recovered = recovered;
        }
    }
}
