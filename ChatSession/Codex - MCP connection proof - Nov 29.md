# Codex - MCP connection proof - Nov 29

> Using the GitHub MCP, list the branches and root files of sarahernandez48/Flow2_Sara.Hernandez_Flezi-A_Option_2

<details><summary>2 previous messages</summary>

> I’m retrieving the repository’s branch list and root directory entries through GitHub MCP now.
>
> <details><summary>Called 2 tools</summary>
>
> MCP tool call
>
> github.get_file_contents
>
> ```json
> {
>   "owner": "sarahernandez48",
>   "repo": "Flow2_Sara.Hernandez_Flezi-A_Option_2",
>   "path": "",
>   "fields": [
>     "type",
>     "name",
>     "path"
>   ]
> }
> ```
>
> ```text
> [{"name":".gitignore","path":".gitignore","type":"file"},{"name":"docs","path":"docs","type":"dir"}]
> ```
>
> MCP tool call
>
> github.list_branches
>
> ```json
> {
>   "owner": "sarahernandez48",
>   "repo": "Flow2_Sara.Hernandez_Flezi-A_Option_2",
>   "perPage": 100,
>   "page": 1
> }
> ```
>
> ```text
> [{"name":"develop","sha":"fc6bf8e836bec2932eb42ca8dd99352bfdfae62b","protected":false},{"name":"docs/design","sha":"b3100b5d191d61835b2d307a5740dee556d242ef","protected":false},{"name":"main","sha":"8ad2ff2ccca8974c199ba41e70ca77e5abc2e452","protected":true}]
> ```
>
> </details>
</details>

Branches:

- `main`
- `develop`
- `docs/design`

Root entries:

- `.gitignore`
- `docs/` (directory)
