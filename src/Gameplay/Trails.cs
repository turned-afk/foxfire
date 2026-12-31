using System;

// Coordinates are in world pixels. A trail and its three shrines share a save slot.
partial class Room
{
    public int width=400, height=224;
    public Box[] shrines;
    public bool Trail { get { return shrines!=null; } }

    Room(string name,int entry,int goal,int sparkX,int sparkY, Box first,Box second,Box third,params Box[] path)
    {
        title=name;
        hint="";
        width=960; height=576;
        start=entry; end=goal; exit=920;
        sx=sparkX; sy=sparkY;
        shrines=new[]{first,second,third};
        blocks.AddRange(path);
    }
    static Box S(int x,int y) { return new Box(x,y,0,0); }
    // -1 is the path from the previous valley, 3 is the high pass.
    public Box Anchor(int index)
    {
        return index<0 ? S(36,start) : index==3 ? S(exit,end) : shrines[index];
    }
    public int Nearby(float x,float y)
    {
        for(int i=-1;i<=3;i++)
        {
            Box p=Anchor(i);
            if(Math.Abs(p.x-x)<=19 && Math.Abs(p.y-y)<4) return i;
        }
        return -2;
    }
    public static readonly int[] vistas={0,5,10,12,14};
    public static readonly Room[] trails={
        // A fork under the arch. The orchard above the entrance is a detour.
        new Room("Сад фонарей",360,201,87,105, S(141,360),S(478,134),S(698,492),
            B(0,360,211,216), B(240,328,88,24), B(347,288,154,32),
            B(287,236,64,16),B(183,200,76,23),B(29,128,119,38),
            B(374,185,59,18),B(445,134,119,31),B(611,183,68,17),
            B(556,257,119,28),B(715,297,75,27),B(822,251,44,15),B(878,201,82,375),
            B(248,449,95,127),B(370,483,105,93),B(508,435,66,141),
            B(607,492,166,84),B(779,432,99,144),B(691,374,60,15))
            .Gem(143,205).Gem(587,355)
            .Signs(S(264,328),S(576,257),S(398,483),S(786,432),S(391,185))
            .Stops(new Site(Feature.Bell,191,360))
            .Bloom(B(96,312,48,8),B(34,268,42,8),B(82,226,43,8),B(0,181,28,8),B(157,157,31,8)),
        // The player begins above the gorge. Two routes lead out of the basin.
        new Room("Подземные воды",146,112,455,489, S(305,344),S(101,503),S(727,228),
            B(0,146,155,41),B(202,189,63,18),B(332,145,60,23),
            B(467,95,124,44),B(610,172,46,16),
            B(29,213,50,16),B(97,274,102,22),B(243,344,131,32),B(0,398,51,178),
            B(63,503,145,73),B(190,425,57,17),B(272,487,68,89),
            B(379,512,130,64),B(423,240,62,120),B(509,392,53,18),
            M(588,470,52,0,-166),B(675,228,104,26),B(711,413,74,163),
            B(820,346,66,230),B(894,268,66,28),B(814,176,49,21),B(876,112,84,23))
            .Spike(384,512,28).Spike(446,240,18).Gem(359,244).Gem(720,329).Drum(847,346)
            .Signs(S(125,146),S(155,274),S(310,487),S(561,95),S(736,413),S(841,176))
            .Stops(new Site(Feature.Fountain,70,503,0,Tuning.JetLift),new Site(Feature.Fountain,531,392,0,Tuning.JetLift)),
        // Two towers with a covered gallery, an undercroft and a rooftop shortcut.
        new Room("Храм заката",454,382,580,59, S(226,233),S(682,488),S(781,144),
            B(0,454,149,122),B(113,353,74,23),B(0,284,50,24),B(169,233,128,44),
            B(74,152,83,18),B(228,107,48,14),F(332,160,40),
            B(416,124,81,197),B(540,81,85,21),B(654,198,45,19),
            B(718,144,122,34),B(898,222,62,22),B(795,287,65,21),
            B(876,382,84,194),B(206,499,127,77),B(269,397,53,15),
            F(389,459,44),B(491,518,65,58),B(602,488,149,88),
            B(762,411,58,18),B(648,332,58,23),B(540,264,49,19))
            .Spike(416,124,27).Spike(273,499,44).Spike(800,287,23)
            .Saw(339,240,0,118).Gem(346,88).Gem(481,402).Gem(849,338).Drum(682,332)
            .Signs(S(124,454),S(251,107),S(517,518),S(567,264),S(847,287))
            .Stops(new Site(Feature.Silk,90,454,189),new Site(Feature.Silk,378,432,102),
                   new Site(Feature.Silk,626,488,212)),
        // A winding ascent on both sides of the storm shaft.
        new Room("Грозовой хребет",504,88,884,468,S(360,382),S(112,122),S(737,315),
            B(0,504,128,72),M(172,461,51,77,0),B(304,382,115,31),
            B(0,352,78,30),B(132,294,57,23),F(255,235,42),B(64,122,109,25),
            B(0,219,47,19),B(365,158,72,124),B(512,108,76,26),F(670,171,47),
            B(482,319,56,22),B(583,405,54,24),B(688,315,102,39),
            B(814,492,146,84),B(675,518,64,58),M(842,394,47,0,-219),
            B(911,249,49,34),B(785,162,50,16),B(879,88,81,24))
            .Spike(375,158,44).Spike(830,492,24).Spike(518,108,31)
            .Saw(198,180,118,0).Saw(598,278,0,78)
            .Gem(273,135).Gem(463,446).Gem(774,165).Drum(54,352)
            .Signs(S(139,294),S(324,382),S(569,108),S(606,405),S(822,162))
            .Stops(new Site(Feature.Sail,95,504,354,Tuning.HighGust),new Site(Feature.Sail,508,319,737,Tuning.Gust),
                   new Site(Feature.Sail,699,518,918,Tuning.Gust),new Site(Feature.Sail,152,122,563,Tuning.Gust)),
        // A high trail, a sunken shrine and a final climb above the clouds.
        new Room("За облаками",289,74,78,492, S(323,119),S(463,482),S(793,259),
            B(0,289,129,42),F(170,219,41),B(266,119,115,42),B(48,121,59,17),
            B(239,328,54,27),B(0,423,46,25),B(52,513,121,63),F(200,443,37),
            B(337,234,50,136),B(398,482,133,94),B(448,319,43,17),
            F(476,168,39),B(568,96,59,38),B(584,257,61,24),M(600,474,39,78,-118),
            B(743,259,101,32),B(874,382,86,194),B(779,468,49,108),
            F(709,142,40),B(884,74,76,26))
            .Saw(139,349,94,0).Saw(508,208,0,113).Saw(770,122,69,0)
            .Spike(342,234,35).Spike(574,96,24).Spike(878,382,20)
            .Gem(211,125).Gem(348,437).Gem(843,148).Drum(819,259)
            .Signs(S(82,289),S(269,328),S(514,482),S(636,257),S(798,468))
            .Stops(new Site(Feature.Mirror,107,289,1),new Site(Feature.Mirror,596,257,0),
                   new Site(Feature.Mirror,468,319,3),new Site(Feature.Mirror,928,382,2))
    };
}
