namespace RoomBookingSystem.Exceptions;

/// <summary>
/// Raised when the input stream closes while the application is waiting for the
/// user, which happens when input is piped in and runs out, or when the user
/// presses Ctrl+D.
/// <para>
/// This deliberately does <b>not</b> derive from <see cref="BookingSystemException"/>.
/// The menu loop catches that base type and carries on, which is right for a bad
/// booking but wrong here: with no input left there is nothing to carry on with,
/// so this exception travels past the menu to <c>Program.Main</c>, which closes
/// the application cleanly instead of looping forever on a prompt nobody can answer.
/// </para>
/// </summary>
public sealed class EndOfInputException : Exception
{
    public EndOfInputException()
        : base("The input stream closed while the application was waiting for input.")
    {
    }
}
