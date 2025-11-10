using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Narration
{
    public class TwineParser : MonoBehaviour
    {
        static public Dictionary<string,PassageRawData> Parse(string source)
        {
            Dictionary<string, PassageRawData> _passages = new Dictionary<string, PassageRawData>();

            PassageRawData _currentPassageRawData = null;
            // Buffer to hold the content of the current passage while we build it
            StringBuilder buffer = new StringBuilder();
            
            // Array that will hold all of the individual lines in the twee source
            string[] lines; 
            
            // Utility array used in various instances where a string needs to be split up
            string[] chunks;
            
            // Split the twee source into lines so we can make sense of it while parsing
            lines = source.Split(new string[] {"\n"}, System.StringSplitOptions.None);

            // Just iterating through the whole file here
            for (long i = 0; i < lines.LongLength; i++)
            {
                if (lines[i].StartsWith("::"))
                {

                    // If we were already building a passage, that one is done.
                    // Wrap it up and add it to the dictionary of passages. 
                    if (_currentPassageRawData != null)
                    {
                        _currentPassageRawData.body = buffer.ToString();
                        _passages.Add(_currentPassageRawData.PassageID, _currentPassageRawData);
                        buffer = new StringBuilder();
                    }
                    // Parse new passage first line 
                    chunks = lines[i].Substring(2).Replace("]", "").Split('[');
                    // We should always have at least a passage title, so we can
                    // start a new passage here with that title.
                    _currentPassageRawData = new PassageRawData();
                    _currentPassageRawData.PassageID = chunks[0].Trim();

                    // If there was anything after the [, the passage has tags, so just
                    // split them up and attach them to the passage.
                    if (chunks.Length > 1)
                    {
                        _currentPassageRawData.tags = chunks[1];
                    }
                }
                else if (_currentPassageRawData != null)
                {
                    buffer.AppendLine(lines[i]);
                }
            }
            if (_currentPassageRawData != null)
            {
                _currentPassageRawData.body = buffer.ToString();
                _passages.Add(_currentPassageRawData.PassageID, _currentPassageRawData);
            }
            return _passages;
        }
    }
}
