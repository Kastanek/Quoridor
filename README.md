# Quoridor

# Overview

Application is a multiplayer implementation of [Quoridor](https://en.wikipedia.org/wiki/Quoridor) game. It is written in
C# and uses Windows Forms for GUI. It uses Client - Server architecture that allows players on the same LAN to play
against each other.

# User Documentation

## Starting the app

There are currently two options to start the app:

1. Compile and run from source

2. Download this folder and run the QuoridorApplication.exe file

## First start

After launching the app you will be presented with Game Menu

### Menu

![](./docsimg/menu.JPG)

There are two options, either Start the game or Join one

### Start Game

![](./docsimg/start.JPG)

Using the `Start Server` button starts a Server on selected address and port. The address has to be a valid IP Address
and the port a value in a range between 1 and 65565.
After the Server is started, you automatically join the Server a client with administrator privileges.

If you plan to play on one computer, the easiest is to use localhost `127.0.0.1` as an address.
On the other hand if you want to play on multiple computers, you have to use you local IP address to start the Server
on.

You can find your local IP address using the `ipconfig` command from the Windows terminal. There you search
for `IPv4 Address` value.

### Join Game

![](./docsimg/join.JPG)

Using the `Join` button joins a Server on specified address and port if the Server is available.

### Lobby

When you succesfully join the game server, you are presented with a game lobby:

![](./docsimg/lobby.JPG)
Here you have multiple options to do:

1. Sit on one of the game positions
    - you can occupy only one position at once
    - the occupied positions determine game players when admin starts the game
2. Chat with other players
    - you can use chat commands also!
3. Start the game if you are admin

The lobby displays:

- current positions of all players
- chat messages
    - messages sent by players
        - these are in color of the players if he occupies any of the four positions
        - links work also
    - information about connections and disconnections of players
    - information about the winner
- when the game ends, the lobby displays the last game state so all players can revel in the final position

### Starting a game

The game is started by admin after clicking the `Start` button.
Unlike the standard Quoridor rules, the app allows admin to start the game for 2-4 players notwithstanding
their position. Therefore, players can experiment with a game of three players and various player positions. If there
are any connected players that are not sat in any position when admin starts the game, they become kibitzers.

### The game
After admin successfully starts the game. Players are presented with the game board.

![](./docsimg/game.JPG)

Here player on turn and remaining number of walls for each player are displayed. Players play until one of them wins. After one of them wins, they return to the lobby and can start a new game.
After returning to lobby, winner is announced in chat na the lobby displays the final game state. When any player sits in or out the lobby resets back to the initial state like after joining.

![](./docsimg/win.JPG)

### Making the moves
Players can make pawn moves, place the wall or show help
#### Pawn move
To make a pawn move, you simply click on a square you want to move to. If the move is valid by the Quoridor rules, the pawn will be moved. If not
nothing will happen.

#### Placing wall
When player hovers over a wall it gets highlighted. After clicking it, it gets placed if the placement is within game rules
#### Show move help
As the game rules can get tricky especially when players face each other, there is an option to display available moves.
This is simply done by clicking on player's current position (his pawn). The help displays not only available moves but also the destination player have to reach in order to win, which is highlighted with pink color.

It looks like this:
![](./docsimg/help.JPG)

After clicking the pawn again, the help disappears.

### Resolving disconnections and leaving the game

The game handles various types of disconnecting.

#### Regular player disconnects during the game
When a player selects the Exit button, they are disconnected from the server and directed back to the main menu. Here, they can either rejoin or create their own server.
If the player chooses the X button, the app will close entirely.
Any players remaining will be redirected to the lobby, with aan empty spot marking the position of the departed player.
The game's state is preserved on the server, enabling the admin to reinstate the game if players rejoin.
When the number of players of the previously abandoned game is the same, the admin will be prompted to decide whether to restore the game state or start a new one.


#### Admin disconnects during the game
When admin selects the Exit button, all players are redirected to lobby, the game state is still preserved, so they may change positions or have a lovely chat and restore the game.
When admin chooses the X button, he gets disconnected from the server, the server stops and all the remaining players are directed back to the Menu

### Chat
Players can talk to each other using the chat, the chat can:
  - be zoomed in and out
  - display clickable links
  - execute commands
#### Commands
Command is a chat message that starts with `!`
Currently, following commands are supported
  - regular player commands
    - `!rules` - returns a link to the game rules
    - `!help` - shows currently supported commands
  - additional admin commands
    - `!players` - returns all connected players IDs and names
    - `!kick <playerID>` - kicks player with <playerID> from server

# Technical documentation

## Client - Server communication
The app uses `System.Net.Sockets`'s `TcpListener`(Server) and `TcpClient` (Clients) classes to communicate over TCP protocol
Server uses writing to and reading from client's `NetworkStream` to communicate with all connected Clients.
Here is a short overview of the most important methods:

```cs
  private string ReadMessageFromStream(NetworkStream stream)
        {
            byte[] bytesLength = new byte[4];
            int bytesRead = ReadFully(stream, bytesLength, 0, 4);
            int messageLength = BitConverter.ToInt32(bytesLength, 0);
            byte[] messageBytes = new byte[messageLength];
            ReadFully(stream, messageBytes, 0, messageLength);
            return Encoding.ASCII.GetString(messageBytes);
        }
```

The app contains 5 projects in the solution

### Server
Contains only one class `Server` that 