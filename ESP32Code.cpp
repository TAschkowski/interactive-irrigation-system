#include <WiFi.h>
#include <WebServer.h>
#include <vector>
#include <ArduinoJson.h>

// WiFi credentials
const char* ssid = "iPhone T";
const char* password = "sicherheeeeeit";

// Data-structure to save Plant-Data
struct PlantData {
    int PlantID;
    int MoistureLowThreshold;
    int MoistureHighThreshold;
    // int TemperatureLowThreshold;
    // int TemperatureHighThreshold;
    int SensorPin;
    int PumpPin;
    int PumpState;
    //int CurrentMoisture;
    //int CurrentTemperature;
    //int CurrentLighting;
};

//Property to controll the activation of the automation; can be controlled/changed by Desktop-Application
bool AutomaticPlantCareActivated = false;

// initialize PlantList (registeredPlants)
// List to store a variable amount of "Plants" -> `std::vector<int>` sublist consisting of int values representing the Plants relevant information,
//which is provided by Desktop Application
std::vector<std::vector<int>> registeredPlants;
// e.g.: 1st entry = PlantID, 2nd entry = minMoistureLevel, 3rd entry = maxMoistureLevel, 4th entry = sensorPin, 5th entry= Actor(Pump)Pin 
//6th entry = PumpState 0/1 (Pump Off / Pump On), ..

// HTTP-Server
WebServer server(80);

void setup() {
 
  Serial.begin(115200);

  // start WiFi
  WiFi.begin(ssid, password);
  while (WiFi.status() != WL_CONNECTED) {
    delay(1000);
    Serial.println("conecting to WiFi...");
  }
  Serial.println("Connected to WiFi.");
  Serial.println(WiFi.localIP());

  // Server-endpoint for receiving and adding of new Plant, should be called when Clicking Confirm when adding new Plant in GUI 
  server.on("/addPlant", HTTP_POST, []() {
      if (server.hasArg("plain")) {
          String body = server.arg("plain");

          // JSON pasring
          StaticJsonDocument<200> doc;
          DeserializationError error = deserializeJson(doc, body);

          if (error) {
              server.send(400, "application/json", "{\"message\":\"Invalid JSON\"}");
              return;
          };

          // Save Plants data in new "Array": create new PlantData and convert into std::vector<int> 
          std::vector<int> plantData;
          plantData.push_back(doc["PlantID"]);
          plantData.push_back(doc["MoistureLowThreshold"]);
          plantData.push_back(doc["MoistureHighThreshold"]);
          plantData.push_back(doc["SensorPin"]);
          plantData.push_back(doc["PumpPin"]);
          plantData.push_back(0); // initialize pumpState as 0 (false/off)
          //plantData.push_back(analogRead(doc["SensorPin"]) CurrentMoisture as element in plantArray (?)

          // configure Pump-pins as output
          pinMode(plantData[4], OUTPUT); //(if PumpPin is 5th entry)
          digitalWrite(plantData[4], LOW); // pumps off as standard

          // add "Array" with registered Plants Informations to registeredPlants List
          registeredPlants.push_back(plantData);

          server.send(200, "application/json", "{\"message\":\"Data received\"}");
      }
      else {
          server.send(400, "application/json", "{\"message\":\"No body received\"}");
      }
      });

    /// Answers with an int representing
    /// whether auto caring is on or not
    server.on("/ping", HTTP_GET, []() {
        // Preparing answer
        StaticJsonDocument<200> JsonStateString;
        JsonStateString["ControllerState"] = 1;

        if (AutomaticPlantCareActivated) {
            JsonStateString["ControllerState"] = 2;
        }

        // Serializing answer
        String response;
        serializeJson(JsonStateString, response);
        // and sending it back
        server.send(200, "application/json", response);
    });

      // server endpoint for changing the Pump(-Pin) assigned to a given plant
      server.on("/change/MoistureActorPin", HTTP_POST, []() {
          if (server.hasArg("plain")) {
              String body = server.arg("plain");

              // JSON parsing
              StaticJsonDocument<200> doc;
              DeserializationError error = deserializeJson(doc, body);

              if (error) {
                  server.send(400, "application/json", "{\"message\":\"Invalid JSON\"}");
                  return;
              }

              int plantID = doc["PlantID"];
              int newPumpPin = doc["NewPumpPin"];
              
              //Find sub-list where first entry = plantID, set the pumppin entry in that sub-list to newPumpPin:
              for (size_t registeredPlantsSearchIndex = 0; registeredPlantsSearchIndex < registeredPlants.size(); registeredPlantsSearchIndex++) {
                  if (registeredPlants[registeredPlantsSearchIndex][0] == plantID) {
                      registeredPlants[registeredPlantsSearchIndex][4] = newPumpPin; 
                      //configure new PumpPin as Output
                      pinMode(registeredPlants[registeredPlantsSearchIndex][4], OUTPUT);
                      digitalWrite(registeredPlants[registeredPlantsSearchIndex][4], LOW); // pump off as standard
                      //send "OK" Statuscode (200)
                      server.send(200, "text/plain", "pump pin succesfully changed");
                      break;
                  }
              } 
              ////send "OK" Statuscode (200)
              //server.send(200, "text/plain", "pump pin succesfully changed");
          }
          else {
              server.send(400, "application/json", "{\"message\":\"No body received\"}");
          }
          });


  //server endpoint for deleting a given Plant in ESP32 (in registeredPlants List)
  server.on("/removePlant", HTTP_POST, []() {
      if (server.hasArg("plain")) {
          String body = server.arg("plain");

          // JSON parsing
          StaticJsonDocument<200> doc;
          DeserializationError error = deserializeJson(doc, body);

          if (error) {
              server.send(400, "application/json", "{\"message\":\"Invalid JSON\"}");
              return;
          }

          int plantID = doc["plantID"];
          //finding sublist where first entry equals given plantID, then delete this sublist
          for (size_t PlantListIterationIndex = 0; PlantListIterationIndex < registeredPlants.size(); PlantListIterationIndex++) {
              if ((!registeredPlants[PlantListIterationIndex].empty()) && registeredPlants[PlantListIterationIndex][0] == plantID) {
                  registeredPlants.erase(registeredPlants.begin() + PlantListIterationIndex);
                  break;
              }

              server.send(200, "application/json", "{\"message\":\"Data received\"}");
          }
      }
          else {
              server.send(400, "application/json", "{\"message\":\"No body received\"}");
          }
      });

  //server endpoint for activating the automatic plant care (irrigation,..) , triggered by GUI e.g. by clicking a button
  server.on("/ActivateAutomation", HTTP_GET, []( ) {
      AutomaticPlantCareActivated = true;
       server.send(200, "text/plain", "Automatic plant care succesfully activated");
      });

  //server endpoint for deactivating the automatic plant care (irrigation,..) , triggered by GUI e.g. by clicking a button
  server.on("/DeactivateAutomation", HTTP_GET, []( ) {
      AutomaticPlantCareActivated = false;
       server.send(200, "text/plain", "Automatic plant care succesfully deactivated");
      });
      
      //universal server endpoint for (manually) activating a actor
      server.on("/actor/off", HTTP_POST, []() {
          if (server.hasArg("plain")) {
              String body = server.arg("plain");

              // JSON parsing
              StaticJsonDocument<200> doc;
              DeserializationError error = deserializeJson(doc, body);

              if (error) {
                  server.send(400, "application/json", "{\"message\":\"Invalid JSON\"}");
                  return;
              }

              int port = doc["Port"];

                      if (AutomaticPlantCareActivated == false) {
                          pinMode(port, OUTPUT);
                          digitalWrite(port, HIGH);  //TODO: Check
                           server.send(200, "text/plain", "Actor succesfully activated.");
                      }
                      else {  server.send(400, "text/plain", "Automatic plant care is already activated!"); }
          }
          else {
              server.send(400, "application/json", "{\"message\":\"No body received\"}");
          }
          });

      //universal server endpoint for (manually) deactivating a water-pump, of a given plant, triggered by GUI e.g. by clicking a button
      

      //universal server endpoint for (manually) deactivating a actor
      server.on("/actor/on", HTTP_POST, []() {
          if (server.hasArg("plain")) {
              String body = server.arg("plain");

              // JSON parsing
              StaticJsonDocument<200> doc;
              DeserializationError error = deserializeJson(doc, body);

              if (error) {
                  server.send(400, "application/json", "{\"message\":\"Invalid JSON\"}");
                  return;
              }

              int port = doc["Port"];

              if (AutomaticPlantCareActivated == false) {
                  pinMode(port, OUTPUT);
                  digitalWrite(port, LOW); //TODO: Check
                   server.send(200, "text/plain", "Actor succesfully deactivated.");
              }
              else {  server.send(400, "text/plain", "Automatic plant care is already activated!"); }         
          }
          else {
              server.send(400, "application/json", "{\"message\":\"No body received\"}");
          }
          });

      // server endpoint for getting the current moisture sensore value of a given plant
      
      // server endpoint for changing the Pump(-Pin) assigned to a given plant
      server.on("/change/MoistureSensorPin", HTTP_POST, []() {
          if (server.hasArg("plain")) {
              String body = server.arg("plain");

              // JSON parsing
              StaticJsonDocument<200> doc;
              DeserializationError error = deserializeJson(doc, body);

              if (error) {
                  server.send(400, "application/json", "{\"message\":\"Invalid JSON\"}");
                  return;
              }

              int plantID = doc["PlantID"];
              int newPumpPin = doc["NewPumpPin"];
              
              //Find sub-list where first entry = plantID, set the pumppin entry in that sub-list to newPumpPin:
              for (size_t registeredPlantsSearchIndex = 0; registeredPlantsSearchIndex < registeredPlants.size(); registeredPlantsSearchIndex++) {
                  if (registeredPlants[registeredPlantsSearchIndex][0] == plantID) {
                      registeredPlants[registeredPlantsSearchIndex][4] = newPumpPin; 
                      //configure new PumpPin as Output
                      pinMode(registeredPlants[registeredPlantsSearchIndex][4], OUTPUT);
                      digitalWrite(registeredPlants[registeredPlantsSearchIndex][4], LOW); // pump off as standard
                      //send "OK" Statuscode (200)
                      server.send(200, "text/plain", "pump pin succesfully changed");
                      break;
                  }
              } 
              ////send "OK" Statuscode (200)
              //server.send(200, "text/plain", "pump pin succesfully changed");
          }
          else {
              server.send(400, "application/json", "{\"message\":\"No body received\"}");
          }
          });

      // server endpoint for changing the allowed moisture range assigned to a given plant
      server.on("/change/MoistureRange", HTTP_POST, []() {
          if (server.hasArg("plain")) {
              String body = server.arg("plain");

              // JSON parsing
              StaticJsonDocument<200> doc;
              DeserializationError error = deserializeJson(doc, body);

              if (error) {
                  server.send(400, "application/json", "{\"message\":\"Invalid JSON\"}");
                  return;
              }

              int plantID = doc["PlantID"];
              int newMoistureLowThreshhold = doc["NewMoistureLowThreshhold"];
              int newMoistureHighThreshhold = doc["NewMoistureHighThreshhold"];

              //Find sub-list where first entry = plantID:
              for (size_t registeredPlantsSearchIndex = 0; registeredPlantsSearchIndex < registeredPlants.size(); registeredPlantsSearchIndex++) {
                  if (registeredPlants[registeredPlantsSearchIndex][0] == plantID) {
                      registeredPlants[registeredPlantsSearchIndex][1] = newMoistureLowThreshhold;
                      registeredPlants[registeredPlantsSearchIndex][2] = newMoistureHighThreshhold;
                      //send "OK" statuscode (200)
                      server.send(200, "text/plain", "Moisture range succesfully changed");
                      break;
                  }
              }
              ////send "OK" Statuscode (200)
              //server.send(200, "text/plain", "pump pin succesfully changed");
          }
          else {
              server.send(400, "application/json", "{\"message\":\"No body received\"}");
          }
          }); 


      // server endpoint for returning the current value of a sensor attached to a given port
      server.on("/sensor/GetValue", HTTP_POST, []() {
          if (server.hasArg("plain")) {
              String body = server.arg("plain");

              // JSON parsing
              StaticJsonDocument<200> doc;
              DeserializationError error = deserializeJson(doc, body);

              if (error) {
                  server.send(400, "application/json", "{\"message\":\"Invalid JSON\"}");
                  return;
              }

              int sensorPin = doc["Port"];
              //get current Value of the moisture sensor
              int measurementValue = analogRead(sensorPin);
              //serialize value via Json               
              StaticJsonDocument<200> JsonMoistureValueResponse;
              JsonMoistureValueResponse["CurrentMeasurementValue"] = measurementValue;
              String jsonResponse;
              serializeJson(JsonMoistureValueResponse, jsonResponse);
              //send value as Json to Server so value can be extracted by application
              server.send(200, "application/json", jsonResponse);
          }
          else {
              server.send(400, "application/json", "{\"message\":\"No body received\"}");
          }
          });

          
  // start server
  server.begin();
}


void loop() {  
    //check if AutomaticPlantCare is Activated and at least one plant is registered:
    
    server.handleClient();
    if (!registeredPlants.empty() && AutomaticPlantCareActivated == true) {
        //automatic irrigation:
        for (size_t PlantIterationIndex = 0; PlantIterationIndex <= registeredPlants.size(); PlantIterationIndex++) {

            int PlantID = registeredPlants[PlantIterationIndex][0];
            int moistureLowThreshold = registeredPlants[PlantIterationIndex][1];
            int moistureHighThreshold = registeredPlants[PlantIterationIndex][2];
            int sensorPin = registeredPlants[PlantIterationIndex][3];
            int PumpPin = registeredPlants[PlantIterationIndex][4];

            int sensorValue = analogRead(sensorPin);

            if (sensorValue < moistureLowThreshold && registeredPlants[PlantIterationIndex][5] == 0) { //Moisture is to low and PumpState is 0/ off
                registeredPlants[PlantIterationIndex][5] = 1;  //set pumpState of that Plant to 1 (on)
                digitalWrite(PumpPin, HIGH);
                Serial.println("Pump " + String(PumpPin) + " automatically activated");
            }
            else if (sensorValue > (moistureHighThreshold - 5) && registeredPlants[PlantIterationIndex][5] == 1) { //Moisture is to high and PumpState is 1/ on
                registeredPlants[PlantIterationIndex][5] = 0; //set Pump(state) off
                digitalWrite(PumpPin, LOW); 
                Serial.println("Pump " + String(PumpPin) + " automatically deactivated");
            }
        }
        delay(1000); //short break between checking
    }
    else {
        // if no Plants registered
        delay(1000);
    }
}