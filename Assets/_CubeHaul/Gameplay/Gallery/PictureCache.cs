using System;
using System.Collections.Generic;

namespace CubeHaul.Gameplay.Gallery
{
    /// <summary>
    /// The last pictures shown, at most <see cref="Capacity"/> of them (Task 57, docs/GALLERY.md): the one unused for
    /// longest is released when a new one needs its place. One being shown is never released, so the cache holds more
    /// than its capacity only while more are on screen. Engine-free: the picture is what <c>create</c> makes, and
    /// <c>release</c> frees it (a texture, in the game).
    /// </summary>
    public sealed class PictureCache<T> where T : class
    {
        sealed class Item
        {
            public string Key;
            public T Picture;
            public int Users;
        }

        readonly Func<string, T> create;
        readonly Action<T> release;
        readonly Dictionary<string, LinkedListNode<Item>> items = new Dictionary<string, LinkedListNode<Item>>(StringComparer.Ordinal);
        /// <summary>The last used first.</summary>
        readonly LinkedList<Item> order = new LinkedList<Item>();

        public PictureCache(int capacity, Func<string, T> create, Action<T> release)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            Capacity = capacity;
            this.create = create ?? throw new ArgumentNullException(nameof(create));
            this.release = release ?? throw new ArgumentNullException(nameof(release));
        }

        public int Capacity { get; }
        public int Count => items.Count;
        /// <summary>How many were made so far (a picture made again counts again).</summary>
        public int Created { get; private set; }

        /// <summary>The picture if it is here, now in use (give it back with <see cref="Return"/>); null otherwise.</summary>
        public T TryTake(string key) => key != null && items.TryGetValue(key, out LinkedListNode<Item> node) ? Use(node) : null;

        /// <summary>The picture, made if it is not here, now in use. Null when it cannot be made (nothing to give back).</summary>
        public T Take(string key)
        {
            if (key == null) return null;
            if (items.TryGetValue(key, out LinkedListNode<Item> node)) return Use(node);
            T picture = create(key);
            if (picture == null) return null;
            Created++;
            items[key] = order.AddFirst(new Item { Key = key, Picture = picture, Users = 1 });
            Trim();
            return picture;
        }

        /// <summary>One user less. The picture stays for the next time while there is room.</summary>
        public void Return(string key)
        {
            if (key == null || !items.TryGetValue(key, out LinkedListNode<Item> node) || node.Value.Users == 0) return;
            node.Value.Users--;
            Trim();
        }

        /// <summary>Releases every picture, in use or not.</summary>
        public void Clear()
        {
            foreach (Item item in order) release(item.Picture);
            items.Clear();
            order.Clear();
        }

        T Use(LinkedListNode<Item> node)
        {
            node.Value.Users++;
            order.Remove(node);
            order.AddFirst(node);
            return node.Value.Picture;
        }

        void Trim()
        {
            for (LinkedListNode<Item> node = order.Last; node != null && items.Count > Capacity;)
            {
                LinkedListNode<Item> before = node.Previous;
                if (node.Value.Users == 0)
                {
                    order.Remove(node);
                    items.Remove(node.Value.Key);
                    release(node.Value.Picture);
                }
                node = before;
            }
        }
    }
}
