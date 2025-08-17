help me build a website where users can vote on cards that are missing from arena.
catalog: 
* it should have an internal catalog of all cards (sourced from scryfall or wizards api) and it should have a way of repeatably running the sourcing function to get updates
* it should know what formats each cards are legal in.
* it should know wheather a card is available on mtg:arena.
* 

tech stack:
DB: postgres database
API: C# dotnet (using identity to support login)
UI: Angular

* System admins can login, no special functionlity for system admins yet
* Users can login, when a user votes on a card this event will be recorded in user_vote table (user_vote_id, card_id, user_id)
* Anonymous Users can find cards and vote on them

the site will be layed out as follows:
* catalog a list allowing you to search through the cards by name (or name fragment)
* card details: showing you what formats its legal in, whether it is on arena or not, home many user votes, how many anonymous votes, and the option for you to vote for it or not, and an image (sourced from scryfall or wizards)
* card votes: like the catalog list, but showing cards that have been voted on, order by highest number of votes descending. but also has format filters available where if you click pioneer for example, it will filter down to cards that are legal in pioneer, but not yet available on arena. Users cannot change their vote for cards that are currently on arena.
* If a user is logged in, they can see a "My Votes" page that shows all the cards they have voted on (in the same format as catalog list)
* Success Page: This shows all the cards that have been voted on (order by highest number of user votes descending) that have been added to arena (also with format filters at the top of the page)