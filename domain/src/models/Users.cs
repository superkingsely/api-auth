

using System;
using System.ComponentModel.DataAnnotations;

public class User
{
    public Guid Id { get; set; }=Guid.NewGuid();
    [MaxLength(100)]
    public string Username { get; set; }="";
    [MaxLength(256)]
    public string Email { get; set; }="";
    [MaxLength(100)]
    public string Password { get; set; }="";
    [MaxLength(256)]
    public string HashPassword { get; set; }="";
}