using Desktop_App.Logic.Creators;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Desktop_App.GUI.ItemControls;
using static Connector;

namespace Desktop_App.Logic
{
    /// <summary>
    /// A class that provides creation/modification
    /// of Items functionality for GUI elements
    /// and (De-)Serializers.
    /// </summary>
    internal class ItemManager
    {
        private delegate bool EqualityChecker();
        private delegate void ItemModifier(Item origin, Item change);

        /// <summary>
        /// An event handler to signal whether
        /// a device's port got modified.
        /// </summary>
        public event EventHandler<ItemChangeArgs> PortModified;

        /// <summary>
        /// A name to set to a new/modified item.
        /// </summary>
        public string? ManagedName { get; set; }
        /// <summary>
        /// Additional information to set to a new/modified item.
        /// </summary>
        public string? ManagedDescription { get; set; }

        /// <summary>
        /// ! This property is used for creation 
        /// ! of deserialized items only.
        /// </summary>
        public int? ManagedId;
        /// <summary>
        /// ! This property is used for creation 
        /// ! of deserialized items only.
        /// </summary>
        public ItemState? ManagedState;

        public ItemManager()
        {
            this.ManagedName = null;
            this.ManagedDescription = null;

            this.ManagedId = null;
            this.ManagedState = null;
        }

        #region Items' Creations Methods

        public Plant CreatePlant(Attribute?[] attributes)
        {
            PlantCreator plantCreator = new PlantCreator(attributes);
            plantCreator.ItemId = this.ManagedId;

            plantCreator.ItemName =
                this.ManagedName ?? plantCreator.ItemName;
            plantCreator.ItemDescription =
                this.ManagedDescription ?? plantCreator.ItemDescription;

            Plant plant = plantCreator.CreateItem() as Plant;
            plant.State = this.ManagedState ?? plant.State;

            return plant;
        }
        public Actor CreateActor(int port)
        {
            ActorCreator actorCreator = new ActorCreator(port);
            actorCreator.ItemId = this.ManagedId;

            actorCreator.ItemName =
                this.ManagedName ?? actorCreator.ItemName;
            actorCreator.ItemDescription =
                this.ManagedDescription ?? actorCreator.ItemDescription;

            Actor actor = actorCreator.CreateItem() as Actor;
            actor.State = this.ManagedState ?? actor.State;

            return actor;
        }
        public Sensor CreateSensor(int port)
        {
            SensorCreator sensorCreator = new SensorCreator(port);
            sensorCreator.ItemId = this.ManagedId;

            sensorCreator.ItemName =
                this.ManagedName ?? sensorCreator.ItemName;
            sensorCreator.ItemDescription =
                this.ManagedDescription ?? sensorCreator.ItemDescription;

            Sensor sensor = sensorCreator.CreateItem() as Sensor;
            sensor.State = this.ManagedState ?? sensor.State;

            return sensor;
        }

        #endregion
        #region Plants' Update Methods

        /// <summary>
        /// Updates state of given <paramref name="plant"/>
        /// by checking and saving it's latest attributes' measurements
        /// into assigned sensors.
        /// </summary>
        /// <param name="plant">The plant to update state of.</param>
        public async Task<bool> UpdatePlantState(Plant plant)
        {
            // Accessing plant's attributes
            Attribute[] attributes =
            {
                plant.Moisture,
                plant.Temperature,
                plant.Lighting
            };
            
            // Calculating average state
            int accuracySum = 0;
            int calculatedStates = 0;
            foreach (Attribute attribute in attributes)
            {
                int sensorPort = attribute.Sensor?.Port ?? -1;
                // If attribute doesn't have any assigned sensor, skip
                if (sensorPort == -1)
                    continue;

                // Measuring attribute otherwise
                ResponseArgs requestResult =
                    await Connector.GetCurrentSensorValue(sensorPort);
                int? measurement = requestResult.Measurement;
                // If measuring succeeded, calculate attribute's accuracy
                if (!(measurement is null))
                {
                    int attributeAccuracy =
                    this.CalculateAttributeAccuracy(measurement,
                                                    attribute.Range,
                                                    attribute.Sensor.LastMeasurement);

                    accuracySum += attributeAccuracy;
                    calculatedStates++;
                }
                // and saving newest measurement to the related sensor
                attribute.Sensor.LastMeasurement = new Measurement()
                {
                    Date = DateTime.Now,
                    Value = requestResult.Measurement
                };
            }
            // If no states were calculated, leave plant as it is
            if (calculatedStates == 0)
                return false;

            // Setting average state of the plant otherwise
            plant.State = (ItemState)(accuracySum / calculatedStates);

            return true;
        }
        /// <summary>
        /// Calculates an accuracy of given <paramref name="measurement"/>
        /// upon specified <paramref name="range"/>.
        /// </summary>
        /// <param name="measurement">The current measurement of an attribute.</param>
        /// <param name="range">The attribute's range of allowed measurements.</param>
        /// <param name="lastMeasurement">The previous measurement of an attribute.</param>
        /// <returns>An accuracy of current measurement as int.</returns>
        private int CalculateAttributeAccuracy(int? measurement,
                                               float?[] range,
                                               Measurement lastMeasurement)
        {
            // * Calculation's pattern
            //        ∨∨∨ Measurements are somewhere here  ∨∨∨
            // Value:     Out     [     Range      ]     Out
            // Time :  >1h | <1h (*since last measurement)| 1h<
            // State: Dead | Sick [ OK | Good | OK ] Sick | Dead
            ItemState[] rangeStates =
            {
                ItemState.Good,
                ItemState.Ok
            };
            // Start attribute's accuracy
            int attributeAccuracy = (int)ItemState.Good + 1;

            float measurePoint = (float)measurement;
            float rangeWidth = Math.Abs((float)range[1] - (float)range[0]);

            // Calculating side subrange's width to iterate recursively
            // * Note: ItemState.Good subrange's width is doubled this way
            float subrangeWidth = (rangeWidth / 2) / rangeStates.Length;
            // The middle point of iteration's subrange
            float subrangeMiddle = (float)range[0] + rangeWidth / 2;

            // Checking, if measurement is in some subrange
            while (range[0] < subrangeMiddle && subrangeMiddle < range[1])
            {
                // Lowering accuracy first in order to stay in allowed states
                attributeAccuracy--;
                // Checking if measurement is in current subrange
                bool isInStepRange = measurement < (subrangeMiddle + subrangeWidth / 2) &&
                                     measurement > (subrangeMiddle - subrangeWidth / 2);
                // If so, returning current accuracy
                if (isInStepRange)
                    return attributeAccuracy;
                // Searching either on to the right or left from current subrange
                subrangeMiddle = measurement > subrangeMiddle ?
                    subrangeMiddle + subrangeWidth : subrangeMiddle - subrangeWidth;
            }

            // If measurement is out of range, look at the time
            DateTime now = DateTime.Now;
            DateTime past = lastMeasurement.Date;

            TimeSpan timeSpan = now - past;
            int pastDays = timeSpan.Days;
            int pastHours = timeSpan.Hours;
            // Checking, if last measurement was made more than hour ago
            bool isTooLate = pastDays != 0 && pastHours > 1;
            // and if it was OK back then
            bool wasOk = lastMeasurement.Value > range[0] &&
                         lastMeasurement.Value < range[1];

            // If it's out of range less than hour, plant's sick (-1)
            // dead (-2) otherwise ╥﹏╥
            attributeAccuracy -= isTooLate && !wasOk ? 2 : 1;
            return attributeAccuracy;
        }

        #endregion
        #region Items' Modification Methods

        /// <summary>
        /// Checks whether <paramref name="change"/> has same properties
        /// as <paramref name="origin"/>.
        /// </summary>
        /// <param name="origin">The original item.</param>
        /// <param name="change">The modified item to compare with original.</param>
        /// <returns>True if both items are same. False otherwise.</returns>
        public bool AreEqualItems(Item origin, Item change)
        {
            // Defining comparison method upon origin's type
            // * Note: each type has it's own Equals() method
            Dictionary<Type, EqualityChecker> equalityCheckers =
                new Dictionary<Type, EqualityChecker>()
                {
                    { typeof(Plant), CompareAsPlants },
                    { typeof(Sensor), CompareAsSensors },
                    { typeof(Actor), CompareAsActors }
                };
            EqualityChecker checkEquality =
                equalityCheckers[origin.GetType()];

            // and checking if both items are the same
            return checkEquality();

            bool CompareAsPlants()
            {
                Plant originalPlant = origin as Plant;
                Plant modifiedPlant = change as Plant;

                return originalPlant.Equals(modifiedPlant);
            }
            bool CompareAsSensors()
            {
                Sensor originalSensor = origin as Sensor;
                Sensor modifiedSensor = change as Sensor;

                return originalSensor.Equals(modifiedSensor);
            }
            bool CompareAsActors()
            {
                Actor originalActor = origin as Actor;
                Actor modifiedActor = change as Actor;

                return originalActor.Equals(modifiedActor);
            }
        }

        /// <summary>
        /// Applies differences of <paramref name="change"/> to
        /// <paramref name="origin"/>.
        /// </summary>
        /// <param name="origin">The original item.</param>
        /// <param name="change">The modified item
        /// to apply changes of to the original.</param>
        public void ModifyItem(Item origin, Item change)
        {
            // Deciding modifying method upon origin's type
            Dictionary<Type, ItemModifier> itemModifiers =
                new Dictionary<Type, ItemModifier>()
                {
                    { typeof(Plant), ModifyPlant },
                    { typeof(Sensor), ModifySensor },
                    { typeof(Actor), ModifyActor }
                };
            ItemModifier applyChanges = itemModifiers[origin.GetType()];
            applyChanges(origin, change);
        }
        /// <summary>
        /// Applies changed properties of <paramref name="change"/>
        /// to <paramref name="origin"/>.
        /// </summary>
        /// <param name="origin">The original plant.</param>
        /// <param name="change">The modified plant
        /// to apply changes of to the original.</param>
        private void ModifyPlant(Item origin, Item change)
        {
            ChangeBasicInfo(origin, change);

            int originId = origin.Id;
            Plant originalPlant = origin as Plant;
            Plant changedPlant = change as Plant;

            // If moisture attribute was changed
            if (!originalPlant.Moisture.Equals(changedPlant.Moisture))
            {
                // Applying changes and notifying controller
                originalPlant.Moisture = changedPlant.Moisture;
                UploadAttributeChanges(changedPlant.Moisture);
            }
            // If temperature attribute was changed
            if (!originalPlant.Temperature.Equals(changedPlant.Temperature))
            {
                // Applying changes and notifying controller
                originalPlant.Temperature = changedPlant.Temperature;
                UploadAttributeChanges(changedPlant.Temperature);
            }
            // If lighting attribute was changed
            if (!originalPlant.Lighting.Equals(changedPlant.Lighting))
            {
                // Applying changes and notifying controller
                originalPlant.Lighting = changedPlant.Lighting;
                UploadAttributeChanges(changedPlant.Lighting);
            }

            async void UploadAttributeChanges(Attribute newAttribute)
            {
                int? newSensorPort = newAttribute.Sensor?.Port;
                int? newActorPort = newAttribute.Actor?.Port;
                float?[] newRange = newAttribute.Range;
                AttributeType attributeType = newAttribute.Type;


                await Connector.ChangeSensorPin(originId, newSensorPort, attributeType);
                await Connector.ChangeActorPin(originId, newActorPort, attributeType);
                await Connector.ChangeRange(originId, newRange, attributeType);
            }
        }
        /// <summary>
        /// Applies changed properties of <paramref name="change"/>
        /// to <paramref name="origin"/>.
        /// </summary>
        /// <param name="origin">The original actor.</param>
        /// <param name="change">The modified actor
        /// to apply changes of to the original.</param>
        private void ModifyActor(Item origin, Item change)
        {
            ChangeBasicInfo(origin, change);

            int originId = origin.Id;
            Actor originalActor = origin as Actor;
            Actor changedActor = change as Actor;

            // If port was changed
            if (originalActor.Port != changedActor.Port)
            {
                // Applying change
                originalActor.Port = changedActor.Port;

                // and notifying PropertiesItemScreen,
                // if it's listening to this ItemManager
                ItemChangeArgs changedPort = new ItemChangeArgs()
                {
                    NewPort = changedActor.Port
                };
                this.PortModified?.Invoke(this, changedPort);
            }
        }
        /// <summary>
        /// Applies changed properties of <paramref name="change"/>
        /// to <paramref name="origin"/>.
        /// </summary>
        /// <param name="origin">The original sensor.</param>
        /// <param name="change">The modified sensor
        /// to apply changes of to the original.</param>
        private void ModifySensor(Item origin, Item change)
        {
            ChangeBasicInfo(origin, change);

            int originId = origin.Id;
            Sensor originalSensor = origin as Sensor;
            Sensor changedSensor = change as Sensor;

            // If port wasn't changed, do nothing
            if (originalSensor.Port == changedSensor.Port)
                return;

            // Resetting last measurement
            originalSensor.LastMeasurement = new Measurement()
            {
                Date = DateTime.Now,
                Value = null
            };
            // and applying port's change otherwise
            originalSensor.Port = changedSensor.Port;

            // Notifying PropertiesItemScreen,
            // if it's listening to this ItemManager
            ItemChangeArgs changedPort = new ItemChangeArgs()
            {
                NewPort = changedSensor.Port
            };
            this.PortModified?.Invoke(this, changedPort);
        }
        /// <summary>
        /// Applies changed basic properties of <paramref name="change"/>
        /// to <paramref name="origin"/>.
        /// </summary>
        /// <param name="origin">The original item.</param>
        /// <param name="change">The modified item
        /// to apply changes of to the original.</param>
        private void ChangeBasicInfo(Item origin, Item change)
        {
            origin.Name = change.Name;
            origin.Description = change.Description;
        }

        #endregion
    }
}