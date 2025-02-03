// Inspired by : https://www.maximumverbosity.net/1GAM/2013/03/twine.html
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
            public string _title = null;
            public string[] _tags;
            public string _body = null;
            public string _character = null;
            public List<PassageLink> _links;
            public EPassageType _ePassageType;
            public List<string> _actions = new List<string>();
            public List<string> _events = new List<string>();
        }

        [System.Serializable]
        public class BattlePassage : TweePassage{
            public BattlePassage(TweePassage basePassage)
            {
                _title = basePassage._title;
                _tags = basePassage._tags;
                _body = basePassage._body;
                _character = basePassage._character;
                _links = basePassage._links;
                _ePassageType = basePassage._ePassageType;
                _actions = basePassage._actions;
            }
            public PassageLink GetVictoryLink()
            {
                return _links[0];
            }
            public PassageLink GetDefeatLink()
            {
                return _links[1];
            }
        }

        [System.Serializable]
        public class PassageLink {
            public string _passageName;
            public string _linkText;
            public List<string> _conditions = new List<string>();
        }
        
        public class StoryParser {

        // Where the magic happens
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
                        currentPassage._body = buffer.ToString();
                        if (currentPassage._ePassageType == EPassageType.Battle) 
                        {
                            BattlePassage battlePassage = new BattlePassage(currentPassage);
                            passages.Add(battlePassage._title, battlePassage);
                        }
                        else
                        {
                            passages.Add(currentPassage._title, currentPassage);                 
                        }
                        buffer = new StringBuilder();
                    }
                    
                    /* I know, I know, a magic number and chained function calls and it's
                    * ugly, but it's not that complicated. A new passage in a twee file
                    * starts with a line like this:
                    *
                    * :: The Passage Begins Here [someTag anotherTag heyThere]
                    *               
                    * What's happening here is when a new passage starts, we ignore the
                    * :: prefix, strip off the ] at the end of the tags, and split the
                    * line on [ into two strings, one of which will be the passage title
                    * while the other has all of the passage's tags, if any are found.
                    */
                    chunks = lines[i].Substring(2).Replace ("]", "").Split ('[');

                    // We should always have at least a passage title, so we can
                    // start a new passage here with that title.
                    currentPassage = new TweePassage
                    {
                        _title = chunks[0].Trim(),
                        _links = new List<PassageLink>()
                    };

                    // If there was anything after the [, the passage has tags, so just
                    // split them up and attach them to the passage.
                    if (chunks.Length > 1) {
                        currentPassage._tags = chunks[1].Trim().Split(' ');  
                        foreach (string s in currentPassage._tags)
                        {
                            if (s.Contains("e:Start"))
                            {
                                firstPassage = currentPassage._title;
                            }
                            else if(s.Contains("c:"))
                            {
                                currentPassage._character = s.Substring(2);
                            }
                            else if (s.Contains("e:End"))
                            {
                                currentPassage._ePassageType = EPassageType.End;
                            }
                            else if (s.Contains("e:SideStory"))
                            {
                                currentPassage._ePassageType = EPassageType.SideStory;
                            }
                            else if (s.Contains("e:Battle"))
                            {
                                currentPassage._ePassageType = EPassageType.Battle;
                            }
                            else if (s.Contains("e:dayPassed"))
                            {
                                currentPassage._events.Add("dayPassed");
                            }
                        }
                        // Set the passage character as "narrator" if no "c:" was found (by default)
                        if (currentPassage._character == null) { currentPassage._character = "narrator"; }
                    }

                } else if (lines[i].StartsWith("[["))
                {
                    PassageLink link = new PassageLink();
                    // '|' is the separator between the response text and link, it not mandatory
                    int pipeIdx = lines[i].IndexOf('|');
                    if (pipeIdx == -1)
                    {
                        link._linkText = link._passageName = lines[i].Replace ("]]", "");
                    }
                    else 
                    {
                        link._linkText = lines[i].Substring(2, pipeIdx-2);
                        string nameCondition = lines[i].Substring(pipeIdx+1).Replace ("]]", "").Trim();
                        pipeIdx = nameCondition.IndexOf('|');
                        if (pipeIdx == -1)
                        {
                            link._passageName = nameCondition;
                        }
                        else
                        {
                            link._conditions = nameCondition.Substring(0, pipeIdx).Split(",").ToList();
                            link._passageName = nameCondition.Substring(pipeIdx+1);
                        }
                    }
                    currentPassage._links.Add(link);
                
                } else if (currentPassage != null) {
                
                    //We check the text for tags to replace with game data.
                    string line = lines[i];
                    
                    buffer.AppendLine(lines[i]);    
                }
            }
            
            // When we hit the end of the file, we should still have the last passage in
            // the file in the buffer. Wrap it up and end it as well.
            if (currentPassage != null) {           
                currentPassage._body = buffer.ToString();
                // Check passage type
                if (currentPassage._ePassageType == EPassageType.Battle) 
                {
                    BattlePassage battlePassage = (BattlePassage)currentPassage;
                    passages.Add(battlePassage._title, battlePassage);
                }
                else
                {
                    passages.Add(currentPassage._title, currentPassage);
                }
            }
        }     
    }
}