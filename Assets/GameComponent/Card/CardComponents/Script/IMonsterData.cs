using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Card
{
    public interface IMonsterCard
    {
        public MonsterData BaseMonsterData { get; set; }
        public int Attack { get; set; }
        public int Hp { get; set; }
        public int DefaultHp { get; set; }
    }
}