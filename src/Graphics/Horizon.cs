using System;
using System.Drawing;

partial class Art
{
    // Each sky has its own zenith, horizon, cloud light, mist, middle and near silhouettes.
    static readonly int[][] skies = {
        new[]{0x231e50,0x985794,0xffac86,0xffdf98,0xc17b91,0x705482,0x423764},
        new[]{0x0b1438,0x294682,0x51acbd,0x9fe5dc,0x498ab0,0x325184,0x242f60},
        new[]{0x1b1234,0x622556,0xc54c63,0xff9671,0x984060,0x612d54,0x391f48},
        new[]{0x111730,0x394780,0x937fc2,0xf5c6eb,0x7365a6,0x4b467d,0x2d2b56},
        new[]{0x453277,0xc06899,0xffb887,0xfff2bf,0xec99a1,0x965e89,0x644374}
    };
    static readonly int[] suns = {273,104,235,295,187,274,227,213,101,297,107,169,193,142,285};
    int chapter, location;
    int[] hues;
    void Wash(int x,int y,int w,int h,int color,int opacity)
    {
        if(w<=0 || h<=0 || opacity<=0) return;
        using(var b=new SolidBrush(Color.FromArgb(opacity,C(color).Color)))
            g.FillRectangle(b,x,y,w,h);
    }
    void Halo(int x,int y,int radius,int color,int strength)
    {
        using(var b=new SolidBrush(Color.FromArgb(Math.Max(1,strength/3),C(color).Color)))
            for(int i=1;i<=48;i++)
            {
                int r=1+radius*i*i/2304;
                g.FillEllipse(b,x-r,y-r,2*r,2*r);
            }
    }
    // Rasterize the union of a group of billows in columns, with a bright lip on the sunward edge.
    void Cloud(Random random,int left,int bottom,int width,int height,int body,int rim,int sun)
    {
        int[] profile=new int[width];
        for(int i=0;i<17;i++)
        {
            int cx=random.Next(width);
            int radius=random.Next(5,Math.Max(7,width/5));
            double rise=height*Math.Sin(cx*Math.PI/width)*(.36+.64*random.NextDouble());
            for(int j=Math.Max(0,cx-radius);j<Math.Min(width,cx+radius);j++)
            {
                double d=(double)(j-cx)/radius;
                profile[j]=Math.Max(profile[j],(int)(rise*Math.Sqrt(1-d*d)));
            }
        }
        for(int i=0;i<width;i++)
        {
            int h=profile[i], x=left+i;
            if(h==0)continue;
            int edge=profile[Math.Max(0,Math.Min(width-1,i+Math.Sign(sun-x)*3))];
            int thickness=Math.Min(h,Math.Max(0,1+h-edge));
            R(x,bottom-h,1,h,body);
            R(x,bottom-h,1,thickness,rim);
            if(h>4)R(x,bottom-h+thickness,1,(h-thickness)/3,Mix(body,rim,.29));
        }
        for(int i=0;i<6;i++)R(left+random.Next(width)-15,bottom+random.Next(1,6),random.Next(5,32),1,body);
    }
    void Mountains(Random r,int sun)
    {
        for(int i=0;i<6;i++)
        {
            int peak=i*84+r.Next(-22,23);
            int top=(chapter==4?126:86)+r.Next(-24,29);
            if(Math.Abs(peak-sun)<56)top+=33;
            int dx=0;
            for(int j=0;j<115;j++)
            {
                dx+=r.Next(-1,2);
                int span=(int)(j*.86+Math.Sin(j*.18)*3)+r.Next(3);
                int split=dx+(int)(Math.Sin(j*.24)*j*.13);
                int baseColor=Mix(hues[5],hues[4],Math.Min(.94,.28+j/110.0));
                int lit=Mix(baseColor,hues[3],chapter==1?.18:.26);
                R(peak+dx-span,top+j,span*2+1,1,baseColor);
                int reach=Math.Max(0,span-Math.Abs(split-dx));
                R(peak+split-(sun<peak?reach:0),top+j,reach,1,lit);
                if(j<37)
                {
                    int snow=Math.Max(0,(int)((37-j)*.31+Math.Sin(j*.49)*4));
                    R(peak+split-(sun<peak?snow:0),top+j,Math.Min(reach,snow),1,Mix(lit,hues[3],.53));
                }
            }
        }
    }
    void Sky(Random r,int sun)
    {
        for(int y=0;y<224;y++)
        {
            double v=Math.Min(2.999,y/51.0);
            R(0,y,400,1,Mix(hues[(int)v],hues[(int)v+1],v%1));
        }
        int sy=chapter==4?64:chapter==1?54:69;
        int radius=chapter==2?44:chapter==1?22:31;
        Halo(sun,sy,140,hues[3],13);
        if(chapter==1)
        {
            for(int x=0;x<400;x+=2)
            {
                int y=(int)(43+17*Math.Sin(x*.034+location)+7*Math.Cos(x*.055));
                int length=(int)(39+11*Math.Sin(x*.099)+r.Next(9));
                for(int k=0;k<8;k++)
                    Wash(x,y-length+k*length/8,2,length/8+1,0x4dfbd6,k*8);
            }
        }
        for(int i=0;i<145;i++)
        {
            int x=r.Next(400),y=r.Next(80);
            if(i%31==0)Star(x,y,0xffe6c6,2);
            else Dot(x,y,Mix(hues[1],White,r.NextDouble()*.65));
        }
        if(chapter!=3)
        {
            Halo(sun,sy,radius*2,hues[3],17);
            for(int y=-radius;y<=radius;y++)
            {
                int w=(int)Math.Sqrt(radius*radius-y*y);
                int color=Mix(chapter==2?0xffb16a:White,chapter==2?0xea4657:hues[3],(y+radius)/(radius*2.0));
                int inner=(radius-1)*(radius-1)-(y+6)*(y+6);
                int end=chapter==1 && inner>0 ? Math.Min(w,8-(int)Math.Sqrt(inner)) : w;
                R(sun-w,sy+y,w+end+1,1,color);
            }
        }
        for(int i=0;i<9;i++)
        {
            int x=i*58-90,y=r.Next(77,114);
            int c=Mix(hues[1],hues[2],.54+r.NextDouble()*.24);
            Cloud(r,x,y,r.Next(75,144),Math.Abs(x+60-sun)<65?11:r.Next(18,54),c,Mix(c,hues[3],.67),sun);
        }
        if(chapter==3)
            for(int i=0;i<6;i++)Cloud(r,i*100-90,53+r.Next(23),155,72,0x343867,0x535481,sun);
        for(int j=0;j<7;j++)
            R(sun+r.Next(-55,18),sy+r.Next(5,25),r.Next(13,57),1,Mix(hues[2],hues[3],.61));
    }
    public void Landscape(int index)
    {
        location=index;
        chapter=index<4?0:index<9?1:index<12?2:index==12?3:4;
        hues=skies[chapter];
        int sun=index<0?289:suns[index];
        Random r=new Random(791+index);
        g=Graphics.FromImage(sky);
        Sky(r,sun);
        g.Dispose();
        g=Graphics.FromImage(far);
        g.Clear(Color.Transparent);
        Mountains(r,sun);
        for(int x=0;x<432;x++)
        {
            int y=(int)(142+18*Math.Sin(x*.038+index)+8*Math.Cos(x*.084)+r.Next(3));
            R(x,y,1,105,hues[5]);
            if(x%4==0)Pine(x,y+5,r.Next(6,23),hues[5]);
        }
        if(chapter==2)
        {
            for(int i=0;i<5;i++)
                Tower(i*99+22,r.Next(108,158),r.Next(2,5),hues[5],Mix(hues[5],hues[6],.56));
        }
        else if(chapter!=1 || index==4)
        {
            int pos=index<0?359:index==0?83:sun<190?313:76;
            Tower(pos,index==0?91:102,4,hues[5],Mix(hues[5],hues[6],.5));
            Tower(pos+(pos<190?56:-60),139,2,hues[5],Mix(hues[5],hues[6],.32));
        }
        if(chapter==1) Falls(r);
        if(chapter==0 || chapter==4)
            for(int j=0;j<4;j++)
                for(int y=64;y<203;y+=2)
                    Wash(sun+51*j-48-y/2,y,j%2==0?10:29,2,0xffdeb0,(int)(19*Math.Sin((y-64)*.022)));
        for(int i=0;i<42;i++)
            Wash(0,102+i*3,432,3,hues[4],Math.Min(173,i*5));
        if(chapter==4)
            for(int i=0;i<7;i++)Cloud(r,i*83-70,167,163,r.Next(18,45),0xde8b9b,0xffdb9f,sun);
        g.Dispose();
        g=Graphics.FromImage(near);
        g.Clear(Color.Transparent);
        for(int x=0;x<432;x++)
        {
            int y=192+(int)(15*Math.Sin(x*.04)+13*Math.Cos(x*.024+index));
            R(x,y,1,94,hues[6]);
            if(x%6==0)Pine(x,y+10,r.Next(14,48),hues[6]);
        }
        if(index>=0 && chapter!=4) FrameScene(r);
        if(index>=0)
        {
            for(int i=0;i<20;i++)Wash(0,164+i*3,432,3,hues[4],i*4);
            if(chapter==0 || chapter==2) Festival(index);
        }
        g.Dispose();
    }
    void Festival(int index)
    {
        int start=index%2==0?0:250;
        int length=chapter==2?205:173;
        for(int i=0;i<length;i++)
        {
            int x=start+i;
            int y=(int)(-3+(chapter==2?49:37)*Math.Sin(i*Math.PI/length));
            Dot(x,y,0x392141);
            if(i%11==0)
            {
                R(x,y,1,3,0x9c5e65);
                R(x-1,y+3,3,5,0xd78e88);
            }
            if(i%55!=28)continue;
            R(x,y,1,10,Ink);
            Halo(x,y+13,26,0xff7239,8);
            Lantern(x,y+13);
        }
    }
    int fallsX;
    void Falls(Random r)
    {
        fallsX=location==6?309:location==5?114:69;
        for(int i=-74;i<=74;i++)
        {
            int top=(int)(79+i*.12+Math.Sin(i*.13)*5)+Math.Max(0,Math.Abs(i)-34)*2;
            R(fallsX+i,top,1,129,0x315482);
            if(Math.Abs(i)>13 && i%5==0)Pine(fallsX+i,top+7,r.Next(19,38),0x315482);
            int band=Math.Abs(i+5);
            if(band>7 && (i<7||i>13) && (i< -22||i> -20))continue;
            int water=band<6?0x589cc1:0x457fa9;
            R(fallsX+i,top,1,118,r.Next(4)==0?0x4c89af:water);
            R(fallsX+i,top,1,r.Next(1,5),0x87c9d2);
            if(i%4==0) R(fallsX+i,top+5,1,r.Next(10,48),0x68abc7);
        }
        for(int i=0;i<27;i++)
            Disc(fallsX+r.Next(-46,44),r.Next(175,193),r.Next(5,14),0x5ca0bf);
        Halo(fallsX,173,68,0xacf1fe,11);
    }
    // Branches are kept in the parallax layer, behind every collision surface.
    void FrameScene(Random r)
    {
        for(int side=0;side<2;side++)
        {
            int dir=side==0?1:-1, origin=side==0?0:431;
            int reach=r.Next(59,130);
            int bark=Mix(hues[6],Ink,.59);
            if(chapter==2 || chapter==3)
            {
                R(origin-dir*4-12,0,26,224,bark);
                for(int i=0;i<reach;i++)
                {
                    int y=57-(int)Math.Sqrt(i*36);
                    R(origin+dir*i,0,1,y,bark);
                    if(i%6==0) R(origin+dir*i,y,2,r.Next(4,22),bark);
                }
                continue;
            }
            for(int i=0;i<reach;i++)
            {
                int x=origin+dir*i, y=(int)(69-Math.Sqrt(i)*6+3*Math.Sin(.13*i));
                R(x,y,1,1+(reach-i)/8,bark);
                if(i%17!=0)continue;
                for(int k=0;k<24;k++)R(x+k*dir,y-k,3,4,bark);
                int baseColor=chapter==1?0x1f4965:0x752957;
                int accent=chapter==1?0x318092:0xe75d76;
                for(int k=0;k<14;k++)
                {
                    int u=x+r.Next(-15,23),v=y-r.Next(10,45),size=r.Next(6,14);
                    Disc(u,v,size,Mix(bark,baseColor,.62));
                    for(int j=0;j<18;j++)
                    {
                        int dx=r.Next(-size,size);
                        int yy=v+(int)Math.Sqrt(size*size-dx*dx)-r.Next(7);
                        R(u+dx,yy,r.Next(2,5),r.Next(1,4),j%4==0?accent:baseColor);
                    }
                }
            }
        }
    }
}
