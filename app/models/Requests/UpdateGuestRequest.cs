namespace HMSApi.app.models.Requests
{
    public class UpdateGuestRequest
    {
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string IdentificationNumber { get; set; } = string.Empty;
    }
}