# Workflow Guide

The goal of this guide is to define (_as much as possible_) some recommendations about major work's aspects during development.
This guide is made for us (Robert, Tom, Tobias) in the first place and will be modified after the development is considered as finished, to abstract and adapt it to future external contributors.

**Following this guidelines is highly recommended for every contributor!** 
(_who wants to sync their code with others and to keep the repository uniform and consistent_)

## Outline

- [Workflow Guide](#workflow-guide)
  - [Outline](#outline)
  - [Communication](#communication)
  - [Git and GitLab](#git-and-gitlab)
    - [Milestones and Issues](#milestones-and-issues)
    - [Issues and Branching](#issues-and-branching)
    - [Branching and Committing](#branching-and-committing)
      - [Commits](#commits)
      - [Merge Requests](#merge-requests)
  - [Coding](#coding)
    - [Structure and Appearance](#structure-and-appearance)
    - [Names](#names)
    - [Comments](#comments)

## Communication

The first important thing we have to keep in mind is our communication.
We surely will misunderstand each other and make failures.
Although we cannot avoid it, we still can easily prevent further bigger problems by just talking and giving some useful feedback to each other.

So we have two main ways to exchange ourselves:
- in chats: either WhatsApp or [Discord](https://discord.gg/BUbsunDBU3)
- in person: obviously (:

These points might seem "obvious" for some of you, but in reality people surprisingly just don't know about them:

1. Don't be shy to ask questions and tell about your work to others. (_There're no mind-readers yet_)
2. Don't ghost and ignore your teammates! (_Especially if they have troubles or questions_)
3. Be kind to other contributors. You still can critique them, but stay constructive and polite.

Finally, **don't hesitate** to tell others you're not going to get your job done till deadline.
**It's okay to fail and talk about it, it's not okay to fail and hide it.**

## Git and GitLab

These chapters explain, how to open/close an issue, create/merge a branch related to your issue and how to work with them in your IDE via terminal.

### Milestones and Issues

The development is subdivided in milestones, which must be defined at least at the final day of the previous one (_except the very first one of course :3_). Following rules are applied to each milestone:

- A single milestone doesn't take longer than two weeks.
- Each milestone has a new functional prototype of the system as it's goal.
- Each prototype wether adds a new feature or enhance an already implemented one.
- Each feature is related to one or many use-cases.

After a milestone is defined, it's features must be turned into issues (_using templates_) and put onto a respective board (_happens automatically via labels_).
These features might get modified in further milestones due an enhancement or encountered (_critical_) bugs, which should be also put on a respective board.

To create an issue/enhancement/bug on the GitLab website, go to `Plan->Issues->New Issue` and fill a respective template.

### Issues and Branching

After an issue is created, you should checkout a respective branch to work on:

1. **On the screen of your issue** scroll a bit down to the button "_Create merge request_." If you see a button "_Create branch_" click on it and skip the next step.
2. Click on the chip on the right of the button, select "Create branch" and confirm.
3. Go to the repository in your IDE and open terminal.
4. Type the following command: `git fetch`
5. Switch to your branch either via IDE UI or this command: `git checkout <your_branch_name>`

**!Attention!** _You must type the exact name of you branch in terminal, otherwise you'll create a completely new one._

### Branching and Committing

#### Commits

After you switched the branch, you can start working on your issue.
To easily track your progress not just for others but also for yourself, try to consistently commit your steps (_with sufficient and meaningful messages_).

For example, instead of doing this:

`git add .`

`git commit -m "Updated Program.cs"`

`git push --force`

Try to get a little bit more detailed like this:

`git add ./File2 ./File3`

`git commit -m "Implemented functionality 'A'"`

`git add ./File1` (_later on_)

`git commit -m "Added functionality A's access into File1 Class"`

(_and so on... until_)

`git push`

This doesn't mean you have to commit every single change you make (_it'd be too much_) but to commit an actual "step"/"improvement"/"implementation" you do.
Depending on how many developers work on the same branch, you might need to `push` your commits more or less often.

#### Merge Requests

After you finished working on your issue, go to the repository on GitLab-Website and create a merge request (_MR_):

1) Go to `Code->Merge Requests->New Merge Request`.
2) Select <_your_branch_> as the source branch (_target should be master or main branch by default_) and click "_Compare branches and continue_."
3) Fill the _MR_ template and click "_Create merge request_."

If there're some MR-conflicts, **you must ask** other developers to take a look on it. **Don't solve any merge conflict in a group project alone!**

If there's no MR-conflicts, congratulations! You may notify others and resolve your MR together, or alone if your issue wan't related to any other.

## Coding

These chapters mostly refer to [common C# code conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions) provided by Microsoft.
Here are the most important of those conventions:

### Structure and Appearance

- Avoid unnecessary lines separations as well as empty lines at the very end of files. For example, instead of code like this:
```c#
internal class Gardener
{

  private Queue<Measurement> SensorData;

  public Gardener() { }



  private void PushSensorData() { }

  public void GetSensorData() { }



  public void DriveActors() { }


}
// empty line
// empty line
```
try to keep your things compact and grouped like this:
```c#
internal class Gardener
{
  private Queue<Measurement> SensorData;

  // Methods are separated from attributes by single line
  public Gardener() { }

  // Some methods can be grouped like these below
  private void PushSensorData() { }
  public void GetSensorData() { }

  // Some can be separated again by a single line
  public void DriveActors() { }
}
```
- Avoid _long statements_, break them in lines of **max. 65** chars length.
- Avoid _inconsistent_ alignment of your code.
- Avoid _overly complex_ coding or provide locally a _sufficient explanation_ instead.
- Pay attention to _right writing_ of words and names.
- Pay attention to name things _meaningful_ and _understandable_.

### Names

- Consider using `PascalCase` for _class'_ and _functions'_ names/attributes as well as for _constants_. For example:
```c#
public class Plant
{
   private readonly int PlantId;

   public string Name { get; set; }
   public string Description { get; set; }

   public Attribute Lighting { get; set; }
   public Attribute Moisture { get; set; }
   public Attribute Temperature { get; set; }

   public State State { get; set; }

   public Plant(string name)
   {
    this.Name = name;
    this.State = State.Dead;
   }

   public int GetId() { return id; }
}
```
- Consider using `camelCase` for local variables and functions' parameters. For example:
```c#
public void UpdatePlantsCache(Plant[] addArr, Plant[] removeArr)
{
  Plant[] currentCache = GetCurrentCache();
  foreach (Plant plant in addArr)
  {
    // perform some calculations...
  }
}
```
### Comments

- Write comments on separate lines. Avoid "_text walls_" and put a separation line above a comment to keep your grouping consistent like this:
```c#
public struct Measurement
{
   // ID of the Sensor, of which  the measurement is from.
   int SensorID { get; set; }

   // Either Temperature, Light or Moisture Measurement.
   Category Category { get; set; }
   DateTime Date { get; set; }
   float Value { get; set; }
}
```
- For documenting functions and/or classes use XML comments (`///`):
```c#
/// <summary>
/// The WareHouse class loads and saves in Desktop App
/// required data such as settings/system values and
/// WinForms' assets.
/// </summary>
internal class WareHouse
{
   public WareHouse() { }

   /// <summary>
   /// Loads saved data from a .json file
   /// </summary>
   /// <param name="key"> The name of a load file </param>
   private void LoadData(string key) { }
}
```