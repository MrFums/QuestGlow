namespace QuestGlow
{
    // The built-in list, used until Quest Glow's server part answers, or when it isn't installed.
    // Worked out from SPT 5.0's quest data the same way the server part does it: every quest on the
    // way to the Collector (Kappa) and to Knock-Knock (Lightkeeper), then the quests that lock each
    // other out, then event quests. C = Collector, L = Lightkeeper, X = lock-out, E = event. Grouped by the
    // trader who gives the quest. A quest can be in more than one part, its flags are added together.
    internal static partial class QuestList
    {
        private static readonly (string Id, Need Need)[] Entries =
        {
            // Skier
            ("5979f9ba86f7740f6c3fe9f2", C),     // Chemical - Part 1
            ("597a0b2986f77426d66c0633", C),     // Chemical - Part 2
            ("597a0e5786f77426d66c0636", C),     // Chemical - Part 3

            // Mechanic
            ("625d6ffcaa168e51321d69d7", L),     // Assessment - Part 1
            ("625d6fff4149f1149b5b12c9", L),     // Assessment - Part 2
            ("625d7001c4874104f230c0c5", L),     // Assessment - Part 3
            ("625d70031ed3bb5bcc5bd9e5", L),     // Key to the Tower
            ("625d7005a4eb80027c4f2e09", L),     // Knock-Knock
            ("625d6ff5ddc94657c21a1625", L),     // Network Provider - Part 1
            ("625d6ffaf7308432be1d44c5", L),     // Network Provider - Part 2
            ("5c0bde0986f77479cf22c2f8", C),     // Shooter Born in Heaven

            // Ragman
            ("5ae4495086f77443c122bc40", C),     // Sew it Good - Part 1
            ("5ae4497b86f7744cf402ed00", C),     // Sew it Good - Part 2

            // Jaeger
            ("5bc4776586f774512d07cf05", C),     // The Tarkov Shooter - Part 1
            ("5bc479e586f7747f376c7da3", C),     // The Tarkov Shooter - Part 2
            ("5bc47dbf86f7741ee74e93b9", C),     // The Tarkov Shooter - Part 3
            ("5bc480a686f7741af0342e29", C),     // The Tarkov Shooter - Part 4

            // Fence
            ("5c51aac186f77432ea65c552", C),     // Collector

            // Lock-outs: starting or completing one quest of a group fails the others for good
            // (the Fail conditions in SPT's quests.json; a quest that only fails when another fails
            // is left out, that is not a choice). Rivals in brackets.
            // Prapor
            ("597a171586f77405ba6887d3", X),     // Big Customer (Chemical - Part 4, Out of Curiosity)
            ("678f6bd1e8d46e40ff021605", X),     // unnamed story quest (1 unnamed story quest)
            ("679cdee4ce3a208fee0ad657", X),     // unnamed story quest (1 unnamed story quest)
            ("67c0970d2669b12ac6034baa", X),     // unnamed story quest (3 unnamed story quests)
            ("68e7e20801bd936405037bee", X),     // unnamed story quest (1 unnamed story quest)
            ("68e9156369a053d132045c56", X),     // unnamed story quest (Choose Your Friends Wisely)
            ("69b052349776545e5a02076a", X),     // unnamed story quest (2 unnamed story quests)
            ("69b1ba3074141c146c03f9af", X),     // unnamed story quest (1 unnamed story quest)
            ("69b2b0cc0a7db6b331031267", X),     // unnamed story quest (1 unnamed story quest)

            // Therapist
            ("5edac34d0bb72a50635c2bfa", X),     // A Difficult Choice (The Huntsman Path - Sadist)
            ("669fa3910c828825de06d69f", X),     // A Healthy Alternative (One Less Loose End)
            ("6abd0ff5d383d797d602d6c4", X),     // Halloween: A New Vaccine (Halloween: Tightening the Quarantine)
            ("6abd18fed383d797d602d6c9", X),     // Halloween: A New Vaccine (Halloween: Tightening the Quarantine)
            ("6abb7e434f0ef29f16066d77", X),     // Halloween: Initial Examination (Halloween: Unexpected Help)
            ("597a160786f77477531d39d2", X),     // Out of Curiosity (Big Customer, Chemical - Part 4)
            ("596a0e1686f7741ddf17dbee", X),     // Supply Plans (Kind of Sabotage)
            ("678fa1463977eb69290a3a06", X),     // unnamed story quest (1 unnamed story quest)

            // Skier
            ("597a0f5686f774273b74f676", X),     // Chemical - Part 4 (Big Customer, Out of Curiosity)
            ("67460662d0fbbc74ca0f7229", X),     // Choose Your Friends Wisely (The Price of Independence, 2 unnamed story quests)
            ("6abb86cddcebb0efbc0fda8f", X),     // Halloween: Tightening the Quarantine (Halloween: A New Vaccine)
            ("6abb92e1505493a036006ee0", X),     // Halloween: Tightening the Quarantine (Halloween: A New Vaccine)
            ("6abb7e59dcebb0efbc0fda7b", X),     // Halloween: Unexpected Help (Halloween: Initial Examination)
            ("674602307e3818d5bb069489", X),     // Hindsight 20/20 (The Price of Independence)
            ("6746053b5b555b53460d9896", X),     // Key Partner (The Price of Independence)
            ("674605df60a98cad1b0ec799", X),     // Killer Argument (The Price of Independence)
            ("596a101f86f7741ddb481582", X),     // Kind of Sabotage (Supply Plans)
            ("674600a366e6a521aa05eb66", X),     // Route Deviation (The Price of Independence)
            ("6745fae369a58fceba10343d", X),     // The Higher They Fly (The Price of Independence)

            // Peacekeeper
            ("669fa38fad7f1eac2607ed46", X),     // One Less Loose End (A Healthy Alternative)

            // Mechanic
            ("6391d90f4ed9512be67647df", X),     // Make Amends (4 unnamed story quests)
            ("6391d912f8e5dd32bf4e3ab2", X),     // Make Amends (4 unnamed story quests)
            ("67b892b832f50fb7ec084426", X),     // unnamed story quest (1 unnamed story quest)
            ("67b892ba0e9aad30720bfc56", X),     // unnamed story quest (1 unnamed story quest)
            ("6894bc838bbdab4ab109929c", X),     // unnamed story quest (Friend from Norvinsk - Part 4)
            ("68ee528e14656881d50657bf", X),     // unnamed story quest (1 unnamed story quest)
            ("69bbfae89ce356593c0e2f35", X),     // unnamed story quest (1 unnamed story quest)

            // Jaeger
            ("6a76466e752258ce02073d07", X),     // Cut Down to the Root (Preserve a Valuable Piece)
            ("5edab4b1218d181e29451435", X),     // The Huntsman Path - Sadist (A Difficult Choice)
            ("68e3a3d2ff05916c250a898b", X),     // unnamed story quest (5 unnamed story quests)

            // Fence
            ("683425dd8f5b18d29a05d9d1", X),     // Between Two Fires [PVE ZONE] (Decisions, Decisions [PVE ZONE], Surprise Gift [PVE ZONE])

            // Ref
            ("6834254f2f0e2a7eb90b62ef", X),     // Decisions, Decisions [PVE ZONE] (Between Two Fires [PVE ZONE], Surprise Gift [PVE ZONE])

            // Lightkeeper
            ("673f61a066e6a521aa04b62b", X),     // Order From Outside (Battery Change)
            ("6a885ad91006f9d30a0ed61b", X),     // Preserve a Valuable Piece (Cut Down to the Root)
            ("6745fdddd3346c216702e0bf", X),     // Simple Side Job (Protect the Sky)
            ("683427418f5b18d29a05d9e3", X),     // Surprise Gift [PVE ZONE] (Between Two Fires [PVE ZONE], Decisions, Decisions [PVE ZONE])
            ("68dac755bf449210f60f0e6e", X),     // unnamed story quest (3 unnamed story quests)
            ("68f2c8d32678e09a2909e1ec", X),     // unnamed story quest (3 unnamed story quests)
            ("68f2cd02fd2f18f1e90d5b05", X),     // unnamed story quest (3 unnamed story quests)
            ("68f2cd1cf2f730ce3808d4d7", X),     // unnamed story quest (3 unnamed story quests)
            ("68f2e2738926b2d0ec025b8e", X),     // unnamed story quest (Make Amends)
            ("68f2e289eb1fc89c530d1e35", X),     // unnamed story quest (Make Amends)
            ("68f2e29b14d336a214013a78", X),     // unnamed story quest (Make Amends)
            ("68f4d992fa1bcd70ee0f4ecb", X),     // unnamed story quest (1 unnamed story quest)
            ("68f4d99acae3aff9900d2144", X),     // unnamed story quest (Make Amends)
            ("68fc083c9586df0c2d000533", X),     // unnamed story quest (1 unnamed story quest)
            ("68fc085cef27fb1d220085d7", X),     // unnamed story quest (Make Amends)
            ("68fc0894c976e4105e0587b2", X),     // unnamed story quest (1 unnamed story quest)
            ("68fc089d55f505875901b8bf", X),     // unnamed story quest (Make Amends)
            ("68fc08a688ef1cb18e0ca60f", X),     // unnamed story quest (Make Amends)
            ("68fc08c5d715af8c6b091498", X),     // unnamed story quest (1 unnamed story quest)
            ("68fc08dc7cbd2b92350f804d", X),     // unnamed story quest (Make Amends)

            // BTR Driver
            ("6744a9dfef61d56e020b5c4a", X),     // Battery Change (Order From Outside)
            ("69c2a2d004de49c8f0055a3d", X),     // Hangover (2 unnamed story quests)
            ("6744ab1def61d56e020b5c56", X),     // Protect the Sky (Simple Side Job)
            ("6744af0969a58fceba101fed", X),     // The Price of Independence (Choose Your Friends Wisely, Hindsight 20/20, Key Partner, Killer Argument, Route Deviation, The Higher They Fly, 1 unnamed story quest)
            ("6745cbee909d2013670a4a55", X),     // The Price of Independence (Choose Your Friends Wisely, Hindsight 20/20, Key Partner, Killer Argument, Route Deviation, The Higher They Fly, 1 unnamed story quest)

            // Radio station
            ("69a961df27397b6c1e098689", X),     // unnamed story quest (2 unnamed story quests)

            // trader_player
            ("69052e18e680c2d3e3034d3a", X),     // Accidental Witness (1 unnamed story quest)
            ("68da36cf7cff54fc6109874a", X),     // Batya (2 unnamed story quests)
            ("68e784b7fa3f1fa3770094ba", X),     // Blue Fire (1 unnamed story quest)
            ("68cbcdc4c964ab83cc0c928e", X),     // Falling Skies (2 unnamed story quests)
            ("68e3a35002661eb2d30ce387", X),     // The Labyrinth (2 unnamed story quests)
            ("6903d779fdfc4078740a4bd0", X),     // They Are Already Here (1 unnamed story quest)
            ("67bdeeee884b40ea9d08b5c4", X),     // unnamed story quest (8 unnamed story quests)
            ("67c9877aff0329206209cb67", X),     // unnamed story quest (3 unnamed story quests)
            ("68588ec88b0cb7b6f80f9339", X),     // unnamed story quest (2 unnamed story quests)
            ("68588ede90466842410d7bb8", X),     // unnamed story quest (1 unnamed story quest)
            ("68588edf975681ee130def28", X),     // unnamed story quest (1 unnamed story quest)
            ("68c00c0ee726287ae60edd72", X),     // unnamed story quest (Falling Skies)
            ("68c6aa0e2f0a1d31380ad618", X),     // unnamed story quest (1 unnamed story quest)
            ("68caba4119f13a8d1b0ad3ac", X),     // unnamed story quest (5 unnamed story quests)
            ("68cd7d6d9510d63fdb05a76a", X),     // unnamed story quest (2 unnamed story quests)
            ("68d68948fa5f24b696041a6d", X),     // unnamed story quest (Batya)
            ("68e3a3abf1bccd83c50a5887", X),     // unnamed story quest (The Labyrinth)
            ("68e79a6301bd936405037b5a", X),     // unnamed story quest (3 unnamed story quests)
            ("68e79a90851650b3be000427", X),     // unnamed story quest (3 unnamed story quests)
            ("68e79a92aded99fd1a06023c", X),     // unnamed story quest (1 unnamed story quest)
            ("68e79a966656898e78015019", X),     // unnamed story quest (1 unnamed story quest)
            ("68ee523e54da3fa9aa01af75", X),     // unnamed story quest (1 unnamed story quest)
            ("68f0f549e3f6be22030204a9", X),     // unnamed story quest (1 unnamed story quest)
            ("68f0f54d0a378517c900226e", X),     // unnamed story quest (1 unnamed story quest)
            ("68f4d9739f8e86cffa043d9e", X),     // unnamed story quest (1 unnamed story quest)
            ("68f4d983469a22a0670b5c38", X),     // unnamed story quest (Make Amends)
            ("68f4d9aaf50153689f033316", X),     // unnamed story quest (1 unnamed story quest)
            ("68f4d9b3f334bd6cdc0c5a15", X),     // unnamed story quest (Make Amends)
            ("68f9ef8a1dbc7a9f81001a87", X),     // unnamed story quest (1 unnamed story quest)
            ("68fc085738c4a9e0060bddfc", X),     // unnamed story quest (Make Amends)
            ("68fc08e1ef27fb1d220085e0", X),     // unnamed story quest (Make Amends)
            ("68ffe7f5955bb2fc200c6f5f", X),     // unnamed story quest (1 unnamed story quest)
            ("68ffe7ff6120149f4f0f2d61", X),     // unnamed story quest (1 unnamed story quest)
            ("68ffe808f4ec6f4d8d078232", X),     // unnamed story quest (1 unnamed story quest)
            ("68ffe8149f98d8e00f0ce6a8", X),     // unnamed story quest (1 unnamed story quest)
            ("68ffe821841a7a1cac00dd05", X),     // unnamed story quest (1 unnamed story quest)
            ("6904244bd56548751f04160c", X),     // unnamed story quest (1 unnamed story quest)
            ("690936935d66e27c220e8feb", X),     // unnamed story quest (1 unnamed story quest)
            ("69095e244b1c72e4860a37ac", X),     // unnamed story quest (1 unnamed story quest)
            ("6909e9db9ce51fc8cd014c6e", X),     // unnamed story quest (1 unnamed story quest)
            ("6913d08bf1f922ac650cc9da", X),     // unnamed story quest (1 unnamed story quest)
            ("6914d59b1bd36f988e0d95bc", X),     // unnamed story quest (3 unnamed story quests)
            ("6914f60df06f0ee753006191", X),     // unnamed story quest (Falling Skies)
            ("69152ae1af875c1a1b083434", X),     // unnamed story quest (Blue Fire, 1 unnamed story quest)
            ("69152d020a086d181f00a0e9", X),     // unnamed story quest (They Are Already Here, 1 unnamed story quest)
            ("691530ed4f8a7c75100a3887", X),     // unnamed story quest (Accidental Witness, 1 unnamed story quest)
            ("6915343638075d35a20d90dd", X),     // unnamed story quest (Batya, 1 unnamed story quest)
            ("691536d636f1a31d7f0d4a51", X),     // unnamed story quest (The Labyrinth, 1 unnamed story quest)
            ("6915bb52dff93d50490eaf54", X),     // unnamed story quest (1 unnamed story quest)
            ("69a044d82c3521e14b023507", X),     // unnamed story quest (2 unnamed story quests)
            ("69baaaae8f45d6b3fa020ade", X),     // unnamed story quest (1 unnamed story quest)
            ("69eb680847f27502e600de57", X),     // unnamed story quest (Choose Your Friends Wisely)
            ("69f1cd1c7a6f9bce6d093bda", X),     // unnamed story quest (1 unnamed story quest)
            ("69fb04933bca906c71052ddc", X),     // unnamed story quest (The Price of Independence)
            ("69fbd2a6abee5a6fcb03fac2", X),     // unnamed story quest (3 unnamed story quests)
            ("69fd0f3ddf3fd2bd5c0d3105", X),     // unnamed story quest (1 unnamed story quest)
            ("69fd18770cf10ab3ea096a1b", X),     // unnamed story quest (1 unnamed story quest)
            ("69fd20990edd2aeacb081867", X),     // unnamed story quest (Hangover)
            ("6a05dfd31681410e9e0b9afc", X),     // unnamed story quest (Hangover)

            // Event quests (the eventQuests in SPT's quest config)
            // Prapor
            ("6a763c7bd31fb1191903fc15", E),     // All-Inclusive Support
            ("6a7637fed31fb1191903fc07", E),     // Fog of War
            ("6a76422ae432ba0a190a7fe4", E),     // Lose the Tail
            ("6a763a2fce9a947b4d0918a6", E),     // Number Temporarily Unavailable

            // Therapist
            ("6ac3ca960cee4580a601b28c", E),     // A Simple Task in a Difficult Place
            ("6ac3d88d14db1a2f3e0787bd", E),     // Extending the Operation
            ("6abd0ff5d383d797d602d6c4", E),     // Halloween: A New Vaccine
            ("6abd18fed383d797d602d6c9", E),     // Halloween: A New Vaccine
            ("6abbbde75f084d06ce014688", E),     // Halloween: Enemy of My Enemy - An Agreement
            ("6abf93f0e6a93c846b0fe382", E),     // Halloween: First Results
            ("6aba7f65443c3da4df01bb3e", E),     // Halloween: Follow-Up Examination
            ("6abfae3485f9ebf648025acc", E),     // Halloween: For the Greater Good
            ("6abf70a8e4732bc101051bf2", E),     // Halloween: High-Risk, High-Reward
            ("6abb7e434f0ef29f16066d77", E),     // Halloween: Initial Examination
            ("6abf92bee6a93c846b0fe37d", E),     // Halloween: Studying the Enemy
            ("6abfb582eac8c75de80bd930", E),     // Halloween: The Final Push
            ("6ac3bc49f3f4480654003d7a", E),     // Hidden Route
            ("6ac4c1d676842fabb501d5aa", E),     // Information Trail
            ("6ac4c42976842fabb501d5b8", E),     // Side Hustle

            // Skier
            ("6abbc2bb71588b5b110f34a5", E),     // Halloween: Blind the Enemy
            ("6abbb8845baa9031ac068833", E),     // Halloween: Coincidence?
            ("6abb99516cdfa16e93028439", E),     // Halloween: Danger Zone
            ("6abbbc647aea5f936906e29d", E),     // Halloween: Enemy of My Enemy
            ("6abfafda95e39cdaad0bda27", E),     // Halloween: For the Greater Good - An Agreement
            ("6abbae9ee591db528505e3e9", E),     // Halloween: Prototyping
            ("6aba40a15ef26da1360746b8", E),     // Halloween: Rumors
            ("6aba7df2bb9829de330494c7", E),     // Halloween: The Best Defense
            ("6abb86cddcebb0efbc0fda8f", E),     // Halloween: Tightening the Quarantine
            ("6abb92e1505493a036006ee0", E),     // Halloween: Tightening the Quarantine
            ("6abb7e59dcebb0efbc0fda7b", E),     // Halloween: Unexpected Help

            // Mechanic
            ("6ac4c726a3ea5ab42a074d3a", E),     // Doxed

            // Ref
            ("6a91840a740be0cff50e0310", E),     // Preliminary Survey
        };
    }
}
