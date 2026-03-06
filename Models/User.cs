namespace UserManagementAPI.Models
{
    /// <summary>
    /// Represents a user in the system.
    /// </summary>
    public record User
    {
        /// <summary>
        /// Unique identifier for the user.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Name of the user.
        /// </summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>
        /// Email address of the user.
        /// </summary>
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// Department the user belongs to.
        /// </summary>
        public string Department { get; set; } = string.Empty;
    }
}
