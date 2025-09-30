// Inspired by : https://www.maximumverbosity.net/1GAM/2013/03/twine.html
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Managers;
using UnityEngine;

namespace TwineParser
{
        [System.Serializable]
        public enum EPassageType{
            Narration,
            SideStory,
            Battle,
            End
        }
    // The passage class, which is just title, tags, and body
        [System.Serializable]
        public class TweePassage {
            public string title = null;
            public string[] tags;
            public string body = null;
            public string characterLeft = null;
            public string characterRight = null;
            public string characterSpeaking = null;
            public string locationName = null;
            public List<PassageLink> links;
            public EPassageType ePassageType;
            public List<string> actions = new List<string>();
            public List<string> events = new List<string>();
        }

        [System.Serializable]
        public class BattlePassage : TweePassage{
            public BattlePassage(TweePassage basePassage)
            {
                title = basePassage.title;
                tags = basePassage.tags;
                body = basePassage.body;
                characterLeft = basePassage.characterLeft;
                links = basePassage.links;
                ePassageType = basePassage.ePassageType;
                actions = basePassage.actions;
            }
            public PassageLink GetVictoryLink()
            {
                return links[0];
            }
            public PassageLink GetDefeatLink()
            {
                return links[1];
            }
        }

        [System.Serializable]
        public class PassageLink {
            public string passageName;
            public string linkText;
            public List<string> conditions = new List<string>();
        }
        
        public class StoryParser {

        public static void Parse(string tweeSource, ref Dictionary<string, TweePassage> passages, ref string firstPassage) 
        {
            passages = new Dictionary<string, TweePassage>();
            // A reference to the passage we're currently building from the source
            TweePassage currentPassage = null;
            
            // Buffer to hold the content of the current passage while we build it
            StringBuilder buffer = new StringBuilder();
            
            // Array that will hold all of the individual lines in the twee source
            string[] lines; 
            
            // Utility array used in various instances where a string needs to be split up
            string[] chunks;
            
            // Split the twee source into lines so we can make sense of it while parsing
            lines = tweeSource.Split(new string[] {"\n"}, System.StringSplitOptions.None);
            
            // Just iterating through the whole file here
            for (long i = 0; i < lines.LongLength; i++) {
                
                // If a line begins with "::" that means a new passage has started
                if (lines[i].StartsWith("::")) 
                {
                    
                    // If we were already building a passage, that one is done.
                    // Wrap it up and add it to the dictionary of passages. 
                    if (currentPassage != null) {
                        currentPassage.body = buffer.ToString();
                        if (currentPassage.ePassageType == EPassageType.Battle) 
                        {
                            BattlePassage battlePassage = new BattlePassage(currentPassage);
                            passages.Add(battlePassage.title, battlePassage);
                        }
                        else
                        {
                            passages.Add(currentPassage.title, currentPassage);                 
                        }
                        buffer = new StringBuilder();
                    }
                    chunks = lines[i].Substring(2).Replace ("]", "").Split ('[');

                    // We should always have at least a passage title, so we can
                    // start a new passage here with that title.
                    currentPassage = new TweePassage
                    {
                        title = chunks[0].Trim(),
                        links = new List<PassageLink>()
                    };

                    // If there was anything after the [, the passage has tags, so just
                    // split them up and attach them to the passage.
                    if (chunks.Length > 1) {
                        currentPassage.tags = chunks[1].Trim().Split(' ');  
                        foreach (string s in currentPassage.tags)
                        {
                            if (s.Contains("e:Start"))
                            {
                                firstPassage = currentPassage.title;
                            }
                            else if(s.Contains("c:"))
                            {
                                currentPassage.characterLeft = s.Substring(2);
                            }
                            else if(s.Contains("c2:"))
                            {
                                currentPassage.characterRight = s.Substring(3);
                            }
                            else if(s.Contains("s:"))
                            {
                                currentPassage.characterSpeaking = s.Substring(2);
                            }
                            else if(s.Contains("l:"))
                            {
                                currentPassage.locationName = s.Substring(2);
                            }
                            else if (s.Contains("e:End"))
                            {
                                currentPassage.ePassageType = EPassageType.End;
                            }
                            else if (s.Contains("e:SideStory"))
                            {
                                currentPassage.ePassageType = EPassageType.SideStory;
                            }
                            else if (s.Contains("e:Battle"))
                            {
                                currentPassage.ePassageType = EPassageType.Battle;
                            }
                            else if (s.Contains("e:dayPassed"))
                            {
                                currentPassage.events.Add("dayPassed");
                            }
                        }
                        // Set the passage character as "narrator" if no "c:" was found (by default)
                        if (currentPassage.characterLeft == null) { currentPassage.characterLeft = "narrator"; }
                    }

                } else if (lines[i].StartsWith("[["))
                {
                    PassageLink link = new PassageLink();
                    // '|' is the separator between the response text and link, it not mandatory
                    int pipeIdx = lines[i].IndexOf('|');
                    if (pipeIdx == -1)
                    {
                        link.linkText = link.passageName = lines[i].Replace ("]]", "");
                    }
                    else 
                    {
                        link.linkText = lines[i].Substring(2, pipeIdx-2);
                        string nameCondition = lines[i].Substring(pipeIdx+1).Replace ("]]", "").Trim();
                        pipeIdx = nameCondition.IndexOf('|');
                        if (pipeIdx == -1)
                        {
                            link.passageName = nameCondition;
                        }
                        else
                        {
                            link.conditions = nameCondition.Substring(0, pipeIdx).Split(",").ToList();
                            link.passageName = nameCondition.Substring(pipeIdx+1);
                        }
                    }
                    currentPassage.links.Add(link);
                
                } else if (currentPassage != null) {
                
                    //We check the text for tags to replace with game data.
                    string line = lines[i];
                    
                    buffer.AppendLine(lines[i]);    
                }
            }
            
            // When we hit the end of the file, we should still have the last passage in
            // the file in the buffer. Wrap it up and end it as well.
            if (currentPassage != null) {           
                currentPassage.body = buffer.ToString();
                // Check passage type
                if (currentPassage.ePassageType == EPassageType.Battle) 
                {
                    BattlePassage battlePassage = (BattlePassage)currentPassage;
                    passages.Add(battlePassage.title, battlePassage);
                }
                else
                {
                    passages.Add(currentPassage.title, currentPassage);
                }
            }
        }     
    }
}