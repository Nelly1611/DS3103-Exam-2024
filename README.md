Case: TrumpVerse
(E-mail from the boss): An urgent task for our fullstack developers!
First of all, this is not a joke! We have just received a call from the U.S. by an employee of
the Trump administration.
They need a Web API with a database where they can store information given by Trump and
the Trump administration. They also need a frontend solution which makes use of the Web
API.
This is the information they need to store in the database:
• TrumpThought: Wise words and news from the president about politics, the state of
the country, thoughts, philosophy, facts about the world etc.
• TrumpMerch: Diverse set of merchandise (products) that can be bought from the
store.
• TrumpStaff: The administration needs to have an overview over the staff helping the
president.
Don’t forget to make documentation pages in wwwroot to help frontend developers
understand how to use the Web API!

Functionality
The main functionality is based on that the Web API has methods that do CRUD (Create,
Read Update, and Delete) to the Database. The methods in the Web API are used from the
frontend through HTTP requests (GET, POST, PUT, DELETE).
The main categories of functionality in the Web API are these:
1. Get all of something
2. Get something by id
3. Get something by other property than id, for example GetByName
4. Create something (including image upload)
5. Update something
6. Delete something
Other details
• The functionality in the frontend makes use of the above mentioned methods.
• The amount and quality of implemented functionality affects the grade.
• When you deliver the solution there must already be a database with at least 8 rows
of information per table in it!
• Note that you are not expected to create relations between the tables/model classes
in the solution.
