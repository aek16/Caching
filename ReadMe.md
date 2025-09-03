## How to Test
I have included a Unit test project (Fin.Cache.Tests) with runnable test to check the functionlity of the code.

## Limitation
- The final requirement regarding notifying consumer when an item gets evicted has been left out (due to time constraints of getting this to you before EOD)
  - If it was to be included I could have used an "Event" and "Subscriber" in C#
- I have not included a remove method in the cache. Can be added however was not specified in the requirements
- Basic Error prevention has been implemented but I have not added formal Error Handling e.g. try/catch
