## Introduction
This is a dirty, haphazardly designed, littered with technical debt, C# "wrapper" for [ce72](https://gitlab.com/ce72)'s otherwise wonderful python [VJA](https://gitlab.com/ce72/vja) project (which is, in turn, a cli for the [Vikunja](https://github.com/go-vikunja/vikunja) self-hostable "to-do list" app).

In actuality, it's more accurate to describe this project as a highly personal, opinionated, "shell" script, lmao.
## Motivations
My primary motivations for this is to simplify the following vja command:
```zsh
vja add --label "🔁" --project "🔁 Routines" -l now "Vikunja: Housekeeping"
```
To something like
```zsh
vjawrapper "Vikunja Housekeeping" --domain "Routines" --status now 
```
Where most of the complexity and business logic to conver the above command to vja's syntax is handled by this project.
It's quite unsatisfactory to copy-paste emojis to the terminal, especially if I'm feeling hectic or while on-the-go. This project is primarily motivated just to avoid typing emojis.

So, if you're still reading this, you might wonder, why<sup>in God's name</sup> is my set-up like this? And also, why do I need emojis in my project titles and labels⁉️
### The Use Case
WIP
### Final remarks
So, as I'd hope ~~there is some meaning to my misery~~ there's a worthwhile explanation to all this complexity. Or at least I'd like to convince myself as such.
## Colophon
Massive gratitude to the aforementioned **ce72**! And by extension, the Vikunja project.

This endeavor uses the [Spectre.Console.Cli](https://github.com/spectreconsole/spectre.console) project <sup>in a wholly unprofessional way</sup>

