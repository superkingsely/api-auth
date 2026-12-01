

using System;

public class Users
{
    public Guid Id { get; set; }=Guid.NewGuid();
    public string Username { get; set; }="";
    public string Password { get; set; }="";
    public string HashPassword { get; set; }="";
}