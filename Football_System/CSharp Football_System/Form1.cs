private void AddReservation(string customerName, DateTime startTime, DateTime endTime, string fieldName, string phone)
{
    ReservationService.AddReservation(customerName, startTime, endTime, fieldName, phone);
}