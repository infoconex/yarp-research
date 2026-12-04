# Read-only Discussions export — approved continuation

Owner response on 2026-12-04: "I approve". Interpreted as approval of the recommendation to keep Activity 4A open and obtain a read-only GraphQL export following checkpoint [5cf962ac](https://github.com/infoconex/yarp-research/commit/5cf962ac90632062d4eb3968f96856029ad31132), not acceptance of a comprehensive assessment. No implementation, new infrastructure spending, workstation resource reservation, upstream writes, experiments or closure authorized.

## Access and preflight

Use a separate already available machine or approved environment, not the reserved experimental workstation. GitHub CLI with an existing authorized login is sufficient if its credential supports public Discussions reads. Never share a token, use debug logs that expose headers, or commit the export. Only queries, not mutations. GitHub documentation confirms the required connections and independent pagination: [Discussions API guide](https://docs.github.com/en/graphql/guides/using-the-graphql-api-for-discussions), [schema](https://docs.github.com/en/graphql/reference/discussions), [gh api](https://cli.github.com/manual/gh_api). Reviewed 2026-12-04; no authenticated live GraphQL execution available to this chat.

### Stage 1 — metadata and denominator

On a separate Mac/Linux terminal with gh already authenticated, run these commands in a new private working directory. They do not retrieve full discussion text yet. Stop if gh reports an error; preserve partial output and report the error without credentials.

```sh
mkdir -p yarp-4a-inventory
cd yarp-4a-inventory
gh --version > cli-version.txt
date -u +%FT%TZ > started-utc.txt
gh api graphql --paginate --slurp -f query='
query($endCursor: String) {
  repository(owner:"dotnet", name:"yarp") {
    nameWithOwner
    discussionCategories(first:50, after:$endCursor) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { id name slug isAnswerable }
    }
  }
}' > categories.json
```

If the first query succeeds:

```sh
gh api graphql --paginate --slurp -f query='
query($endCursor: String) {
  repository(owner:"dotnet", name:"yarp") {
    nameWithOwner
    discussions(first:50, after:$endCursor,
      orderBy:{field:CREATED_AT,direction:ASC}) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes {
        id number title url createdAt updatedAt closed closedAt locked
        isAnswered answerChosenAt answer { id url }
        category { id name slug isAnswerable }
        author { login } authorAssociation upvoteCount
        comments(first:1) { totalCount }
      }
    }
  }
}' > inventory.json
```

The inventory command uses a single paginated connection; nested comments selection only requests a count, not comment pages. Do not treat that count as a nested-reply count. Check both JSON files for errors, null repositories/nodes, repeated cursors, terminal hasNextPage=false and consistent totalCount. Record finish UTC and archive just stage-one files:

```sh
date -u +%FT%TZ > finished-utc.txt
zip yarp-4a-inventory.zip categories.json inventory.json started-utc.txt finished-utc.txt cli-version.txt
```

Upload the ZIP privately to Activity 4A chat. Do not push it to a public repo. The assistant will inspect it in the next requested turn and use actual totals to plan the remaining collection. This is staged deliberately to qualify access before a potentially lengthy export. GitHub's GraphQL repository connection defaults to both answered and unanswered when the answer filter is omitted; do not presume closed threads included until validated by returned closed flags and independent state/count checks. Use live schema introspection to verify filter support (including states) and cross-check category totals, answerability, and IDs. A nontransactional export is not a point-in-time database snapshot.

## Stage 2 — collection specification, not yet executed

For each discovered discussion, fetch canonical body (bodyText or body), timestamps, state, category, public author association, answer metadata, votes/reaction counts and comments. Paginate independently by discussion number with repository.discussion(number:...) and comments(first:50, after:cursor); preserve totalCount, pageInfo, comment id, url, body, timestamps, author login/association, isAnswer, replies totalCount. For each top-level comment with replies, independently paginate node(id:...) inline fragment DiscussionComment with replies(first:50, after:cursor), same fields and replyTo {id}. Resolve marked-answer ID against collected comment/reply IDs. For poll discussions, separately collect options and vote totals. Re-read inventory metadata after collection and compare stable creation cutoff and changed records. Preserve page timestamps, query and variables, API errors, rate-limit failures and non-null ID sets; respect rate limits and stop rather than loop on repeated cursors. No downloaded attachments or private metadata required. Raw public bodies are temporary private working evidence, not bulk republished in research repository. Persist derived summaries, minimal quotes, URLs, counts and reproducible retrieval methods only. No full export claimed until terminal cursors, provider totals, unique IDs, missing records and drift reconciled. Stage 2 commands will be qualified against actual stage 1 output; no product software or experiment code.

## Status

Approval recorded; export procedure prepared from official documentation; access and export NOT RUN. Existing 14-record checkpoint preserved. No change to accepted research, shared coordination or 8C resources. Owner acceptance remains pending after completed research.
