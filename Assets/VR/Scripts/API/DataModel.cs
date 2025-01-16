[System.Serializable]
public class PlayerData
{
    public string message;
    public string name;
    public string email;
    public ServerPlayerProgress player_progress;
}

[System.Serializable]
public class ServerPlayerProgress
{
    public int door_id;
    public int game_id;
}

[System.Serializable]
public class APIResponse
{
    public int status; // Represents the status of the response
    public string message; // Stores the error message
}
[System.Serializable]
public class ErrorResponse
{
    public int status; // Represents the status of the response
    public string error; // Stores the error message
}