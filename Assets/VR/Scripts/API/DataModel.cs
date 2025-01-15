using System;

[Serializable]
public class ServerPlayerProgress
{
    public string door_id;
    public string game_id;
}

[Serializable]
public class User
{
    public int id;
    public string google_id;
    public string name;
    public string email;
    public string avatar;
    public string created_at;
    public string updated_at;
    public string instagram_user_id;
    public ServerPlayerProgress player_progress;
}

[Serializable]
public class ApiResponse
{
    public string access_token;
    public User user;
    public ServerPlayerProgress player_progress;
}
