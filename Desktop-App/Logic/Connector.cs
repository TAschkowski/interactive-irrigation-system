using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

/// <summary>
/// The Connector class provides Http-Connection related methods
/// that can be used by Desktop App to communicate with the ESP32.
/// </summary>
public static class Connector
{
    public static HttpClient _httpClient = new HttpClient()
    {
        BaseAddress = new Uri("http://127.0.0.1:8000/") // (IP of the ESP32: http://192.168.178.167 )
    };
    public static bool IsAutoCaring = false;

    /// <summary>
    /// Sends a ping to check, if ESP32 is listening to requests.
    /// </summary>
    /// <returns>A ResponseArgs object with information about request's result.</returns>
    public static async Task<ResponseArgs> Ping()
    {
        // Default answer
        string requestResult = "ESP32 is ready to operate (✿◠‿◠)";
        RequestStatus requestStatus = RequestStatus.Success;
        int? pong = 1;

        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync("/ping");
            if (!response.IsSuccessStatusCode)
                throw new NotSupportedException($"{response.StatusCode}");

            string responseContent = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseContent);
            pong = responseJson.GetProperty("ControllerState").GetInt32();
        }
        catch (HttpRequestException hre)
        {
            requestResult = $"An error occurred while contacting ESP32 (◎_◎;) " +
                            $"Code: {hre.HResult}";
            requestStatus = RequestStatus.Error;
            pong = null;
        }
        catch (NotSupportedException nse)
        {
            requestResult = $"Failed contacting ESP32 ╥﹏╥ " +
                            $"Code: ({nse.Message})";
            requestStatus = RequestStatus.Fail;
            pong = 0;
        }

        return new ResponseArgs(requestResult, requestStatus, pong);
    }

    /// <summary>
    /// Sends the (relevant information of the) plant to the ESP32,
    /// so it can be saved in registeredPlants List in ESP32.
    /// </summary>
    /// <param name="plant">The Plant object to send.</param>
    /// <returns>A ResponseArgs object with information about request's result.</returns>
    public static async Task<ResponseArgs> AddPlantToESP32(Plant plant)//(TODO: extend to send also Temperature and Lightning related  Informations)
    {
        // Default answer
        string requestResult = $"{plant.Name} was successfully registered in ESP32 (✿◠‿◠)";
        RequestStatus requestStatus = RequestStatus.Success;

        //serializing relevant information of the plant with Json, for right now only moisture-relevant information
        var plantInformation = new
        {
            PlantID = plant.Id,
            MoistureLowThreshold = plant.Moisture.Range[0], //assuming first element in plant.Moisture range[] is for LowThreshold
            MoistureHighThreshold = plant.Moisture.Range[1], //assuming second element in plant.Moisture range[] is for LowThreshold
            SensorPin = plant.PumpSenPin, //Sensor Pin of Moisture-Sensor (int)
            PumpPin = plant.PumpActPin,
        };

        string jsonData = JsonSerializer.Serialize(plantInformation);
        using var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

        //send Json serialized Data to ESP32 via Http Post
        try
        {
            using HttpResponseMessage response =
                await _httpClient.PostAsync("/addPlant", content);
            //(ESP32 Url is provided by _httpClient, only endPoint ("/addPlant") is provided -> endPoint set up in ESP32 for adding plant there                                                                               
            if (!response.IsSuccessStatusCode)
            {
                requestResult = $"Failed registering {plant.Name} in ESP32 ╥﹏╥ " +
                                $"Code: {response.StatusCode}";
                requestStatus = RequestStatus.Error;
            }
        }
        catch (HttpRequestException hre)
        {
            requestResult = $"An error occurred while uploading {plant.Name} (◎_◎;) " +
                            $"Code: {hre.HResult}";
            requestStatus = RequestStatus.Error;
        }

        return new ResponseArgs(requestResult, requestStatus);
    }
    /// <summary>
    /// Sends request to ESP32 to delete a plant from registeredPlants List in ESP32.
    /// </summary>
    /// <param name="plant">The plant to delete from ESP32.</param>
    /// <returns>A ResponseArgs object with information about request's result.</returns>
    public static async Task<ResponseArgs> DeletePlantFromESP32(Plant plant)//(or directly int plantID as Param(?))
    {
        // Default answer
        string requestResult = "Plant was successfully removed from ESP32 (✿◠‿◠)";
        RequestStatus requestStatus = RequestStatus.Success;

        var plantsID = new { plantID = plant.Id };
        string jsonData = JsonSerializer.Serialize(plantsID);
        using var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

        //send Http request to ESP32 with Information plantID:
        try
        {
            using HttpResponseMessage response =
                await _httpClient.PostAsync("/removePlant", content);

            if (!response.IsSuccessStatusCode)
            {
                requestResult = $"Failed removing {plant.Name} from ESP32 ╥﹏╥ " +
                                $"Code: ({response.StatusCode})";
                requestStatus = RequestStatus.Fail;
            }
        }
        catch (HttpRequestException hre)
        {
            requestResult = $"An error occurred while deleting {plant.Name} (◎_◎;) " +
                            $"Code: {hre.HResult}";
            requestStatus = RequestStatus.Error;
        }

        return new ResponseArgs(requestResult, requestStatus);
    }

    /// <summary>
    /// Sends request to ESP32 to start the automatic plant care (automatic irrigation).
    /// </summary>
    /// <returns>A ResponseArgs object with information about request's result.</returns>
    public static async Task<ResponseArgs> ActivateAutomaticPlantCare()
    {
        // Default answer
        string requestResult = "Automatic plant care was successfully activated (✿◠‿◠)";
        RequestStatus requestStatus = RequestStatus.Success;

        try
        {
            using HttpResponseMessage response =
                await _httpClient.GetAsync("/ActivateAutomation");
            if (!response.IsSuccessStatusCode)
            {
                requestResult = $"Failed activating automatic plant care ╥﹏╥ " +
                                $"Code: ({response.StatusCode})";
                requestStatus = RequestStatus.Fail;
            }
        }
        catch (HttpRequestException hre)
        {
            requestResult = $"An error occurred while activating automatic plant care (◎_◎;) " +
                            $"Code: {hre.HResult}";
            requestStatus = RequestStatus.Error;
        }

        return new ResponseArgs(requestResult, requestStatus);
    }
    /// <summary>
    /// Sends request to ESP32 to stop the automatic plant care (automatic irrigation).
    /// </summary>
    /// <returns>A ResponseArgs object with information about request's result.</returns>
    public static async Task<ResponseArgs> DeactivateAutomaticPlantCare(){
        // Default answer
        string requestResult = "Automatic plant care was successfully deactivated (✿◠‿◠)";
        RequestStatus requestStatus = RequestStatus.Success;

        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync("/DeactivateAutomation");
            if (!response.IsSuccessStatusCode)
            {
                requestResult = $"Failed deactivating automatic plant care ╥﹏╥ " +
                                $"Code: ({response.StatusCode})";
                requestStatus = RequestStatus.Fail;
            }
        }
        catch (HttpRequestException hre)
        {
            requestResult = $"An error occurred while deactivating automatic plant care (◎_◎;) " +
                            $"Code: {hre.HResult}";
            requestStatus = RequestStatus.Error;
        }

        return new ResponseArgs(requestResult, requestStatus);
    }

    /// <summary>
    /// Sends a request to ESP32 to change actor's pin assigned to
    /// specified plant's <paramref name="attributeType"/>.
    /// </summary>
    /// <param name="plantId">The id of a plant to change actor's pin of.</param>
    /// <param name="newActorPin">The new pin to set.</param>
    /// <param name="attributeType">The attribute of a plant
    /// to change actor's pin of.</param>
    /// <returns>A ResponseArgs object with information about request's result.</returns>
    public static async Task<ResponseArgs> ChangeActorPin(int plantId, int? newActorPin, AttributeType attributeType)
    {
        // Default answer
        string requestResult = "Actor's pin was successfully changed in ESP32 (✿◠‿◠)";
        RequestStatus requestStatus = RequestStatus.Success;

        // Serializing pin's change
        var actorInfo = new
        {
            PlantID = plantId,
            NewActorPin = newActorPin ?? -1
        };
        string jsonData = JsonSerializer.Serialize(actorInfo);
        using var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

        try
        {
            // Defining endPoint and sending a request
            string endPoint = $"/change/{attributeType}ActorPin";
            using HttpResponseMessage response = await _httpClient.PostAsync(endPoint, content);

            // Dealing with fails
            if (!response.IsSuccessStatusCode)
            {
                requestResult = $"Failed changing actor's pin in ESP32. ╥﹏╥ " +
                                $"Code: {response.StatusCode}";
                requestStatus = RequestStatus.Fail;
            }
        }
        // Dealing with errors
        catch (HttpRequestException hre)
        {
            requestResult = $"An error occurred while changing actor's pin (◎_◎;) " +
                            $"Code: {hre.HResult}";
            requestStatus = RequestStatus.Error;
        }

        return new ResponseArgs(requestResult, requestStatus);
    }
    /// <summary>
    /// Sends request to ESP32 to change the moisture's sensor's pin
    /// assigned to given plant.
    /// </summary>
    /// <param name="plantId">The ID of the plant.</param>
    /// <param name="newSensorPin">The new pin to set.</param>
    /// <param name="attributeType">The attribute of a plant
    /// to change sensor's pin of.</param>
    /// <returns>A ResponseArgs object with information about request's result.</returns>
    public static async Task<ResponseArgs> ChangeSensorPin(int plantId, int? newSensorPin, AttributeType attributeType)
    {
        // Default answer
        string requestResult = "Sensor's pin was successfully changed in ESP32 (✿◠‿◠)";
        RequestStatus requestStatus = RequestStatus.Success;

        // Serializing pin's change
        var newPlantInformation = new
        {
            PlantID = plantId,
            NewSensorPin = newSensorPin ?? -1
        };
        string jsonData = JsonSerializer.Serialize(newPlantInformation);
        using var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

        try
        {
            // Defining endPoint and sending a request
            string endPoint = $"/change/{attributeType}SensorPin";
            using HttpResponseMessage response = await _httpClient.PostAsync(endPoint, content);

            // Dealing with fails
            if (!response.IsSuccessStatusCode)
            {
                requestResult = $"Failed changing plant's sensor's pin in ESP32 ╥﹏╥ " +
                                $"Code: {response.StatusCode}";
                requestStatus = RequestStatus.Fail;
            }
        }
        // Dealing with errors
        catch (HttpRequestException hre)
        {
            requestResult = $"An error occurred while changing sensor's pin (◎_◎;) " +
                            $"Code: {hre.HResult}";
            requestStatus = RequestStatus.Error;
        }

        return new ResponseArgs(requestResult, requestStatus);
    }
    /// <summary>
    /// Sends request to ESP32 to change the moisture range of given plant.
    /// </summary>
    /// <param name="plantId">The ID of the plant to change moisture range of.</param>
    /// <param name="newRange">The new range to apply to selected plant's moisture.</param>
    /// <param name="attributeType">The attribute of a plant
    /// to change range of.</param>
    /// <returns>A ResponseArgs object with information about request's result.</returns>
    public static async Task<ResponseArgs> ChangeRange(int plantId, float?[] newRange, AttributeType attributeType)
    {
        // Default answer
        string requestResult = $"{attributeType}'s range was successfully changed in ESP32 (✿◠‿◠)";
        RequestStatus requestStatus = RequestStatus.Success;

        // Serializing range's change
        var newPlantInformation = new
        {
            PlantID = plantId,
            NewMoistureLowThreshold = (int?)newRange[0] ?? 0,
            NewMoistureHighThreshold = (int?)newRange[1] ?? 0,
        };
        string jsonData = JsonSerializer.Serialize(newPlantInformation);
        using var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

        try
        {
            // Defining endPoint and sending a request
            string endPoint = $"/change/{attributeType}Range";
            using HttpResponseMessage response = await _httpClient.PostAsync(endPoint, content);

            // Dealing with fails
            if (!response.IsSuccessStatusCode)
            {
                requestResult = $"Failed changing {attributeType}'s range in ESP32 ╥﹏╥ " +
                                $"Code: {response.StatusCode}";
                requestStatus = RequestStatus.Fail;
            }
        }
        // Dealing with errors
        catch (HttpRequestException hre)
        {
            requestResult = $"An error occurred while changing {attributeType}'s range (◎_◎;) " +
                            $"Code: {hre.HResult}";
            requestStatus = RequestStatus.Error;
        }

        return new ResponseArgs(requestResult, requestStatus);
    }

    /// <summary>
    /// Sends request to ESP32 to retrieve the current measurement of a sensor connected to the given pin/port on ESP32.
    /// </summary>
    /// <param name="port">the port/pin the sensor is connected to on the ESP32 Board.</param>
    /// <returns>A ResponseArgs object with information about request's result with
    /// an integer value of the sensor's measurement or null, if measuring fails.</returns>
    public static async Task<ResponseArgs> GetCurrentSensorValue(int port) //or (Sensor sensor)
    {
        // Default answer
        string requestResult = "Successfully requested moisture value (✿◠‿◠)";
        RequestStatus requestStatus = RequestStatus.Success;
        int? measurement = null;

        var sensorPin = new
        {
            Port = port,
        };
        string jsonData = JsonSerializer.Serialize(sensorPin);
        using var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

        try
        {
            using HttpResponseMessage response =
                await _httpClient.PostAsync("/sensor/GetValue", content);

            if (!response.IsSuccessStatusCode)
                throw new NotSupportedException($"{response.StatusCode}");

            string responseContent = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseContent);
            measurement = responseJson.GetProperty("CurrentMeasurementValue").GetInt32();
        }
        catch (HttpRequestException hre)
        {
            requestResult = $"An error occurred while measuring (◎_◎;) " +
                            $"Code: {hre.HResult}";
            requestStatus = RequestStatus.Error;
        }
        catch (NotSupportedException nse)
        {
            requestResult = $"Failed measuring via ESP32 ╥﹏╥ " +
                            $"Code: ({nse.Message})";
            requestStatus = RequestStatus.Fail;
        }

        return new ResponseArgs(requestResult, requestStatus, measurement);
    }
    /// <summary>
    /// Function for manually activating an actor.
    /// </summary>
    /// <returns>A ResponseArgs object with information about request's result.</returns>
    public static async Task<ResponseArgs> ActivateActor(int port) 
    {
        // Default answer
        string requestResult = "Actor was successfully activated via ESP32 (✿◠‿◠)";
        RequestStatus requestStatus = RequestStatus.Success;

        var PortPin = new
        {
            Port = port,
        };
        string jsonData = JsonSerializer.Serialize(PortPin);
        using var pumpPin = new StringContent(jsonData, Encoding.UTF8, "application/json");

        //send Json serialized Data to ESP32 via Http Post
        try
        {
            using HttpResponseMessage response =
                await _httpClient.PostAsync("/actor/on", pumpPin); 
            if (!response.IsSuccessStatusCode)
            {
                requestResult = $"Failed activating an actor. ╥﹏╥ " +
                                $"Code: {response.StatusCode}";
                requestStatus = RequestStatus.Fail;
            }
        }
        catch (HttpRequestException hre)
        {
            requestResult = $"An error occurred while activating an actor (◎_◎;)" +
                            $"Code: {hre.HResult}";
            requestStatus = RequestStatus.Error;
        }

        return new ResponseArgs(requestResult, requestStatus);
    }
    /// <summary>
    /// Function for manually deactivating an actor.
    /// </summary>
    /// <returns>A ResponseArgs object with information about request's result.</returns>
    public static async Task<ResponseArgs> DeactivateActor(int port) 
    {
        // Default answer
        string requestResult = "Actor was successfully deactivated via ESP32 (✿◠‿◠)";
        RequestStatus requestStatus = RequestStatus.Success;

        var PortPin = new
        {
            Port = port,
        };
        string jsonData = JsonSerializer.Serialize(PortPin);
        using var pumpPin = new StringContent(jsonData, Encoding.UTF8, "application/json");

        //send Json serialized Data to ESP32 via Http Post
        try
        {
            using HttpResponseMessage response =
                await _httpClient.PostAsync("/actor/off", pumpPin);
            if (!response.IsSuccessStatusCode)
            {
                requestResult = $"Failed deactivating an actor ╥﹏╥ " +
                                $"Code: {response.StatusCode}";
                requestStatus = RequestStatus.Fail;
            }
        }
        catch (HttpRequestException hre)
        {
            requestResult = $"An error occurred while deactivating an actor (◎_◎;) " +
                            $"Code: {hre.HResult}";
            requestStatus = RequestStatus.Error;
        }

        return new ResponseArgs(requestResult, requestStatus);
    }

    /// <summary>
    /// An EventArgs derived class
    /// used to pass requests' answers between controls.
    /// </summary>
    public class ResponseArgs : EventArgs
    {
        /// <summary>
        /// The answer line to send to parent control.
        /// </summary>
        public string Response { get; set; }
        /// <summary>
        /// The result of a request to be processed by caller.
        /// </summary>
        public RequestStatus Status { get; set; }
        /// <summary>
        /// The measurement's value to send to parent control.
        /// </summary>
        public int? Measurement { get; set; }

        public ResponseArgs(string response, RequestStatus status, int? measurement = null)
        {
            this.Response = response;
            this.Status = status;
            this.Measurement = measurement;
        }
    }
    /// <summary>
    /// An enum for indication sent requests' status.
    /// </summary>
    public enum RequestStatus
    {
        Error,
        Fail,
        Success
    }
}