namespace DoctorsApplication.ViewModels
{
    public  class Appointment
    {
        public String patientName { get; set; }
        public String DoctorName { get; set; }
        public DateOnly appointmentDate { get; set; }
        public TimeOnly appointmentTime { get; set; }
    }
}
