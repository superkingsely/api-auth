


public static class MapReg
{
    public static User ToUser(this CreateUserDto dto)
    {
        return new User
        {
            Username = dto.Username ?? string.Empty,
            Email = dto.Email ?? string.Empty,
            Password = dto.Password ?? string.Empty
        };
    }
}