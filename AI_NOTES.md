# AI Notes

## Tools used

- GitHub Copilot / VS Code coding assistance

## Helpful prompts

1. "Create a .NET 8 Web API service that reads multiple date formats, calls Open-Meteo asynchronously, and caches one JSON file per date."
2. "Build a React table that has loading and API error states and includes sorting and filtering interactions."
3. "Generate focused tests for parsing the supported date formats and rejecting impossible dates."

## Incorrect or less-than-ideal AI suggestion

An initial API-URL pattern could have used a date range with the response arrays. I changed it to call Open-Meteo with a single date for both `start_date` and `end_date`, making the cache filename and first returned daily value unambiguous. This was checked against the exercise example and the resulting JSON shape.

## Parts written intentionally

- The date parsing formats and invalid-date behavior were reviewed manually to ensure `April 31` is rejected rather than normalized.
- The cache and API error persistence behavior were written explicitly so every valid date gets a stable entry and repeated runs avoid unnecessary API calls.
- The UI loading, filtering, sorting, row-detail interaction, and visible error handling were reviewed manually to meet the exercise acceptance criteria.
