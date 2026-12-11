using NUnit.Framework;
using Sem1Lab10;
using System;

namespace Sem1Lab10Tests
{
    [TestFixture]
    public class ExampleTests
    {
        [Test]
        public void AddPlayer_AddsToBothCollections()
        {
            var server = new GameServer();
            var p = new Player { Login = "Test", Level = 1, Health = 100, IsOnline = true };

            bool result = server.AddPlayer(p);

            Assert.That(result, Is.True);
            Assert.That(server.PlayersList.Count, Is.EqualTo(1));
            Assert.That(server.PlayersDict.ContainsKey("Test"), Is.True);
        }

        [Test]
        public void AddPlayer_ReturnsFalse_WhenLoginExists()
        {
            var server = new GameServer();
            server.AddPlayer(new Player { Login = "Test", Level = 1, Health = 100 });

            bool result = server.AddPlayer(new Player { Login = "Test", Level = 2, Health = 50 });

            Assert.That(result, Is.False);
            Assert.That(server.PlayersList.Count, Is.EqualTo(1));
        }

        [Test]
        public void DisconnectPlayer_SetsIsOnlineToFalse()
        {
            var server = new GameServer();
            server.AddPlayer(new Player { Login = "Test", IsOnline = true });

            bool result = server.DisconnectPlayer("Test");

            Assert.That(result, Is.True);
            Assert.That(server.PlayersDict["Test"].IsOnline, Is.False);
        }

        [Test]
        public void DisconnectPlayer_ReturnsFalse_WhenNotFound()
        {
            var server = new GameServer();
            bool result = server.DisconnectPlayer("NoOne");
            Assert.That(result, Is.False);
        }

        [Test]
        public void FindByLogin_WorksCorrectly_BothMethods()
        {
            var server = new GameServer();
            server.AddPlayer(new Player { Login = "Alice" });
            server.AddPlayer(new Player { Login = "Bob" });

            Assert.That(server.FindByLoginDict("Bob").Login, Is.EqualTo("Bob"));
            Assert.That(server.FindByLoginList("Bob").Login, Is.EqualTo("Bob"));

            Assert.That(server.FindByLoginDict("Charlie"), Is.Null);
            Assert.That(server.FindByLoginList("Charlie"), Is.Null);
        }

        [Test]
        public void MovePlayerToRoom_MovesBetweenRooms()
        {
            var server = new GameServer();
            server.AddPlayer(new Player { Login = "Alice" });
            server.CreateRoom("Room1");
            server.CreateRoom("Room2");

            server.MovePlayerToRoom("Alice", "Room1");
            Assert.That(server.Rooms["Room1"], Contains.Item("Alice"));

            server.MovePlayerToRoom("Alice", "Room2");
            Assert.That(server.Rooms["Room1"], Does.Not.Contain("Alice"));
            Assert.That(server.Rooms["Room2"], Contains.Item("Alice"));
        }

        [Test]
        public void MovePlayerToRoom_Throws_WhenPlayerNotFound()
        {
            var server = new GameServer();
            server.CreateRoom("Room1");

            Assert.Throws<InvalidOperationException>(() => server.MovePlayerToRoom("Ghost", "Room1"));
        }
    }
}
