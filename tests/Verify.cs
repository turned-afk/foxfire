using System;
using System.Collections.Generic;
using System.IO;
class Verify
{
    class Node
    {
        public World w;
        public string path;
        public double rank;
    }
    static int[] moves = { 0, 2, 1, 16, 18, 17, 21, 53, 49, 65, 41, 34, 38, 36, 22, 70, 69, 66, 33, 37, 42, 10, 50, 54, 4 };
    static bool Stable(World w,int x,int y)
    {
        if(!w.room.Trail || w.room.Nearby(x,y)<-1) return true;
        if(w.dash!=0) return false;
        World still=w.Copy();
        for(int i=0;i<7;i++) still.Step(0);
        return still.ground>=0 && !still.dead && Math.Abs(still.x+4-x)<18 && Math.Abs(still.y+13-y)<2;
    }
    static Node Find(Node start, int X, int Y, bool win, bool star, int site=-1)
    {
        int keep=start.w.room.Trail?68:95;
        Random random = new Random(31);
        List<Node> set = new List<Node> { start };
        for (int tick = 0; tick < 27; tick++)
        {
            var next = new List<Node>();
            var seen = new HashSet<long>();
            foreach (Node n in set)
                foreach (int input in moves)
                {
                    World w = n.w.Copy();
                    int j = 0;
                    for (; j < 9; j++)
                    {
                        w.Step(input);
                        if (w.dead)
                            break;
                        if (site>=0 ? w.AtSite()==site && (input&64)==0 : win ? w.won
                            : star
                                ? w.star
                                : Y==-2 ? w.grab && w.y<=71 : Y==-1 ? w.bounced : Math.Abs(w.x + 4 - X) < 10 && Math.Abs(w.y + 13 - Y) < 6 && w.ground >= 0 && Stable(w,X,Y))
                            return new Node { w = w, path = n.path + new string((char)input, j + 1) };
                        if (w.won)
                            break;
                    }
                    if (w.dead || w.won || w.y > w.room.height-15)
                        continue;
                    long key = (int)(w.x / 5) * 10000000 + (int)(w.y / 5) * 100000 +
                               (int)((w.vy + 10) * 2) * 1000 + (int)((w.vx + 10) * 2) * 10 +
                               (w.ready ? 1 : 0) + (w.ground >= 0 ? 2 : 0) + ((input & 16) > 0 ? 4 : 0);
                    if (!seen.Add(key))
                        continue;
                    double rank = Math.Abs(w.x + 4 - X) + Math.Abs(w.y + 13 - (Y==-2?66:Y==-1?w.room.padY:Y)) * .83 + (w.ready ? 0 : 24) +
                                  (w.ground >= 0 ? -8 : 0) + random.Next(30);
                    next.Add(new Node { w = w, path = n.path + new string((char)input, 9), rank = rank });
                }
            next.Sort((a, b) => a.rank.CompareTo(b.rank));
            if (next.Count > keep)
                next.RemoveRange(keep, next.Count - keep);
            set = next;
        }
        return null;
    }

    static Node Path(Node n,params int[] steps)
    {
        for(int i=0;n!=null && i<steps.Length;i+=2)
            n=Find(n,steps[i],steps[i+1],false,false);
        return n;
    }
    static Node Finish(Node n,Room r)
    {
        if(n==null)return null;
        if(r==Room.all[4]) n=Path(n,363,84);
        if(r==Room.all[6]) n=Path(n,315,-2);
        if(r==Room.all[10]) n=Path(n,353,98);
        if(r.padX!=0)n=Find(n,r.padX,-1,false,false);
        return n==null ? null : Find(n,r.exit,r.end,true,false);
    }
    static void Check(int i)
    {
        Room r=Room.all[i];
        Node first=new Node{w=new World(r),path=""};
        Node n=first;
        if(i==2)n=Path(n,126,73);
        if(i==9)n=Path(n,151,72);
        if(i==11)n=Path(n,149,181,205,61);
        Node mid=n;
        if(n!=null && r.cx>0)n=Path(n,r.cx,r.cy);
        Node checkpoint=n;
        n=Finish(n,r);
        Node origin=(i==2||i==4||i==6||i==8||i==10||i==12||i==14)?checkpoint:(i==11?mid:first);
        if(i==6 && origin!=null) origin=Path(origin,315,-2);
        Node s=origin==null?null:Find(origin,r.sx,r.sy+6,false,true);
        bool restart=r.cx==0 || Finish(new Node{w=new World(r,true),path=""},r)!=null;
        Console.WriteLine("{0}: mid {1} flag {2} restart {3} ticks {4} star {5}",i+1,mid!=null,checkpoint!=null,restart,n==null?"FAIL":n.path.Length.ToString(),s!=null);
        if(n!=null)File.WriteAllBytes("route"+i+".bin",System.Text.Encoding.ASCII.GetBytes(n.path));
    }
    // Each route starts at a safe landing. The last two routes check the detour
    // and a continuous walk back from the pass to the previous valley.
    static readonly int[][][] stops = {
        new[]{new int[0],new[]{280,328,320,236},new[]{631,183,734,297,815,432},new[]{819,432,716,374,748,297},new[]{233,200},new[]{731,297,605,257,418,288,280,328}},
        new[]{new[]{219,189},new[]{221,425},new[]{310,487,445,512,530,392,743,413,875,346},new[]{837,176},new[]{310,487},new[]{718,228,540,392,455,512,311,487,212,425,305,344,152,274,228,189}},
        new[]{new[]{145,353},new[]{290,397,508,518},new[]{781,411,703,332,674,-1,679,198},new[]{831,287},new[]{258,107,466,124},new[]{787,411,652,488,508,518,407,459,291,397}},
        new[]{new int[0],new[]{165,294,28,219,86,122},new[]{264,235,358,158,558,108,694,171},new[]{932,249,821,162},new int[0],new[]{734,315,500,319,354,382}},
        new[]{new[]{190,219},new[]{357,119,467,319},new[]{916,382},new[]{815,259},new[]{265,328,218,443},new[]{798,259,608,257,471,319,454,482,219,443,264,328}}
    };
    static void Walk(int code)
    {
        int i=code/10, leg=code%10;
        Room r=Room.trails[i];
        int start=leg<4?leg-1:leg==5?3:new[]{0,1,0,2,0}[i];
        var n=new Node {w=new World(r,false,false,start),path=""};
        var steps=stops[i][leg];
        for(int j=0;j<steps.Length;j+=2)
        {
            n=Find(n,steps[j],steps[j+1],false,false);
            if(n==null){Console.WriteLine("FAIL {0} waypoint {1}",code,j/2);return;}
        }
        Box dest = r.Anchor(leg<4?leg:-1);
        n=leg==4?Find(n,r.sx,r.sy,false,true):Find(n,dest.x,dest.y,false,false);
        Console.WriteLine("{0} {1}",code,n==null?"FAIL":n.path.Length.ToString());
        if(n!=null) File.WriteAllBytes("routeT"+i+"-"+leg+".bin",System.Text.Encoding.ASCII.GetBytes(n.path));
    }
    // Try each shortcut from a nearby shrine or entrance, with ordinary input.
    static void CheckSite(int code)
    {
        int i=code/10, j=code%10;
        Room r=Room.trails[i];
        Site p=r.sites[j];
        int[][] anchors={new[]{0},new[]{1,1},new[]{-1,0,1},new[]{-1,0,2,1},new[]{-1,2,0,2}};
        var n=new Node {w=new World(r,false,false,anchors[i][j]),path=""};
        if(code==11) n=Path(n,310,487,445,512);
        if(code==21) n=Path(n,292,397);
        if(code==42) n=Path(n,357,119,467,319);
        if(code==32) n=Path(n,871,492);
        if(n!=null) n=Find(n,p.x,p.y,false,false,j);
        if(n!=null)
        {
            n.w.Step(64);
            if(n.w.active!=j || n.w.dead) n=null;
        }
        if(code==0 && n==null) Console.WriteLine("bell unreachable");
        if(code==0 && n!=null)
        {
            foreach(Box b in r.blocks.GetRange(r.petals,4))
            {
                n=Path(n,b.x+b.w/2,b.y);
                if(n==null){Console.WriteLine("step {0}",b.y);break;}
            }
            if(n!=null)n=Path(n,59,128);
        }
        Console.WriteLine("shortcut {0} {1}",code,n==null?"FAIL":"OK");
    }
    public static void Main(string[] args)
    {
        var ids=new List<int>();
        if(args.Length>0 && args[0]=="sites")
        {
            for(int i=0;i<Room.trails.Length;i++)
                for(int j=0;j<Room.trails[i].sites.Length;j++) ids.Add(i*10+j);
            System.Threading.Tasks.Parallel.ForEach(ids,new System.Threading.Tasks.ParallelOptions {MaxDegreeOfParallelism=4},CheckSite);
            return;
        }
        if(args.Length>0 && args[0]=="trails")
        {
            if(args.Length==1) for(int i=0;i<5;i++)for(int j=0;j<6;j++)ids.Add(i*10+j);
            for(int j=1;j<args.Length;j++) ids.Add(int.Parse(args[j]));
            System.Threading.Tasks.Parallel.ForEach(ids,new System.Threading.Tasks.ParallelOptions {MaxDegreeOfParallelism=4},Walk);
            return;
        }
        if(args.Length==0)for(int i=0;i<Room.all.Length;i++)ids.Add(i);
        else foreach(string arg in args)ids.Add(int.Parse(arg)-1);
        System.Threading.Tasks.Parallel.ForEach(ids,new System.Threading.Tasks.ParallelOptions {MaxDegreeOfParallelism=4},Check);
    }
}
