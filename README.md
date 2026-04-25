# Leaderboard
This is a submission for Foxy's Islands Practical Exam.

![Leaderboard_Demo](Leaderboard_Demo.gif)

---

## Project Overview
- **GameManager** - The game manager is the "client" that handles the player data and can be modified through the serialized fields in the GameManager object.
- **Leaderboard** - A component that handles the display an animation of the leaderboard UI.
- **LeaderboardGen** - Randomly generates the leaderboard data using random number generators and a name generator package. It acts as the class that fetches data from the database.
- **LeaderboardEntry** - A helper component that sets up a LeaderboardEntry prefab to reflect the given data.
- **LeaderboardEntryData** - a structure that reflect the data in a given database (in this case, the player name, coins, and level).

The **Leaderboard** is called when the leaderboard button is clicked. It retrieves an ordered list of **LeaderboardEntryData** from **LeaderboardGen** which also insert the player data from **GameManager**. The data is then used to create instances of the **LeaderboardEntry** prefab to reflect said data and finally populate the **Leaderboard**.

## How to Run
**Unity Version:** Unity 6000.3.10f1
1. Open the leaderboard scene in the Scenes folder.
2. Play the opened scene.
3. Press the trophy button at the upper right side of the screen.

## Workflow
First, the project framework was chosen. Canvas UI and TMPro were chosen to simplify the process of animating the leaderboard using the DOTween package. Next, a simple layout for the leaderboard was created to show the specific data entries required. A prefab for a single entry and a LeaderboardEntry helper component was also created to be instantiated onto the leaderboard. LeaderboardEntryData was the structure created to hold each player name, coins, and level. Then, a simple LeaderboardGen was implemented to randomly generate entries and simulate the retrieval of ordered data from a database. The Leaderboard component was created to handle the retrieved data and create entries based on them. Finally, I implemented animations using DOTween, added UI sprites and icons, improved the layout, and added additional features such as alternating entry colors and a "Scroll to me" button so the animation can be played even without the rebuilding the leaderboard.

## How AI was Used
Co-pilot was mainly used to autofill sections of code that it was able to predict correctly. Claude was used to fix a specific animation bug with the following being the exact prompt used:
>why does this snippet of my Unity code print: "[Leaderboard] Scrolling to self entry at position 0"? the _selfEntry RectTransform even spawned at the correct position, but it's position is being controlled by a VerticalGroup component
> 
>// Scrolls the leaderboard to the player's own entry
>{
>    _entryParent.anchoredPosition = Vector2.zero; // Reset scroll position before scrolling to self entry
>
>   if (_selfEntry != null)
>   {
>       Vector2 selfEntryPos = _selfEntry.anchoredPosition;
>       _entryParent.DOAnchorPosY(7300, 1f);
>       Debug.Log(\$"[{this}] Scrolling to self entry at position {selfEntryPos.y}");
>    }
>    else
>    {
>       Debug.LogWarning(\$"[{this}] WARNING: Self entry not found. Cannot scroll to self entry.");
>   }
>}

## Time Taken
- Planning and Layout - **~30 minutes**
- Scripting the major components - **~2 hours**
- Animating, debugging and polishing - **~1 hour**
- UI and quality of life improvements - **~1 hour**

## Challenges
I encountered some challenges using the Canvas UI because of some inconsistencies of when and how it gets displayed. To be specific, I was encountering issues when moving or deleting certain objects or components, causing the UI element to display differently. I also experienced a bug I was unfamiliar with and had to get help from AI. Another challenge I encountered was the time constraint. I decided to spend an extra ~30 minutes to polish the project further.
