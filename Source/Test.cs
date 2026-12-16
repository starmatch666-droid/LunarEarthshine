using System;
class Test {
    static void Check(double actual,double expected){
        if(!(Math.Abs(actual-expected)<1e-8))throw new Exception(actual+" != "+expected);
    }
    static void Main(){
        Check(Lighting.Night(10,0),0);Check(Lighting.Night(0,10),0);
        Check(Lighting.Night(-3,0),.5);Check(Lighting.Night(-6,0),1);
        Check(Lighting.Night(-70,5000),1);Check(Lighting.Night(-60,12500),.5);
        Check(Lighting.Night(-60,20000),0);Check(Lighting.Night(-70,150000),0);
        Check(Lighting.Earth(30,1),1);Check(Lighting.Earth(30,-1),0);
        Check(Lighting.Earth(-10,1),0);Check(Lighting.Earth(30,0),1/Math.PI);
        Check(Lighting.Gain(0,false),0);Check(Lighting.Gain(0,true),.48);
        Check(Lighting.Gain(1,true),1);
        for(int i=-90;i<=90;i++)
        for(int j=-100;j<=100;j++){
            double k=Lighting.Earth(i,j/100d);
            if(!(k>=-1e-12 && k<=1))throw new Exception("out of range");
        }
        Console.WriteLine("PASS: 15 boundary checks and 36381 Earth elevation / phase samples");
    }
}
