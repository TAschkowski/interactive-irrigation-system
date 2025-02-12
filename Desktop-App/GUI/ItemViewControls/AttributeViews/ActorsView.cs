using System.Collections.Generic;
using System.Windows.Forms;

namespace Desktop_App.GUI.ItemControls.AttributeViews
{
    /// <summary>
    /// A WF's UserControl element that provides
    /// preview functionality of Actor's unique properties.
    /// </summary>
    public partial class ActorsView : UserControl
    {
        /// <summary>
        /// The actor this preview control is created for.
        /// </summary>
        private readonly Actor ReferencedActor;

        public ActorsView(Actor actor, List<Plant> plantsCache)
        {
            InitializeComponent();
            this.ReferencedActor = actor;

            // Showing actor's information
            this.PortTextBox.Text = actor.Port.ToString();
            foreach (Plant plant in plantsCache)
            {
                // Getting plant's attributes singed by names
                Attribute?[] plantAttributes =
                {
                    plant.Moisture,
                    plant.Temperature,
                    plant.Lighting
                };

                // Looking for attributes referenced actor is assigned to
                char[] assignments =
                    this.PickAssignedAttributes(plantAttributes);

                // and showing matches to the user
                if (assignments.Length != 0)
                    this.FillAssignmentTextBox(plant.Name, assignments);
            }
        }

        /// <summary>
        /// Searches for attributes referenced actor is assigned to.
        /// </summary>
        /// <param name="plantAttributes">Attributes to search at.</param>
        /// <returns>A char[] of attributes' names' first letters
        /// the referenced actor is assigned to.</returns>
        private char[] PickAssignedAttributes(Attribute?[] plantAttributes)
        {
            List<char> assignments = new List<char>();
            foreach (Attribute attribute in plantAttributes)
            {
                if (attribute?.Actor is null)
                    continue;

                if (attribute.Actor.Equals(this.ReferencedActor))
                    assignments.Add(attribute.Type.ToString()[0]);
            }

            return assignments.ToArray();
        }
        /// <summary>
        /// Shows text about matched plant's attributes' assignments.
        /// </summary>
        /// <param name="plantName">The name of a plant
        /// to provide attributes' info about.</param>
        /// <param name="assignments">The attributes' names' first letters
        /// the referenced actor is assigned to.</param>
        private void FillAssignmentTextBox(string plantName, char[] assignments)
        {
            this.AssignmentTextBox.Text += $"- {plantName} " +
                $"({string.Join("", assignments)})\n";
        }
    }
}