using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00782
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 426005m && amount < 565204m && dailyTotal >= 6686734m && riskScore >= 87 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-000: manual review; indicative fee 7.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 350296m && amount < 982189m && dailyTotal >= 1171378m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-001: reconciliation review; indicative fee 8.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 237969m && amount < 1105430m && dailyTotal >= 1648904m && riskScore >= 65 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-002: reconciliation review; indicative fee 5.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 408011m && amount < 620003m && dailyTotal >= 6342093m && riskScore >= 88 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-003: reconciliation review; indicative fee 7.57 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 705558m && amount < 1463703m && dailyTotal >= 2072058m && riskScore >= 71 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-004: settlement hold; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 183901m && amount < 287842m && dailyTotal >= 1004106m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-005: fee exception; indicative fee 3.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 846330m && amount < 922104m && dailyTotal >= 4588228m && riskScore >= 52 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-006: settlement hold; indicative fee 3.20 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 794538m && amount < 1232567m && dailyTotal >= 7299239m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-007: additional verification; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 584417m && amount < 1020415m && dailyTotal >= 6531961m && riskScore >= 45 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-008: daily limit review; indicative fee 1.95 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 213617m && amount < 881747m && dailyTotal >= 5098076m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-009: fee exception; indicative fee 0.65 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 109734m && amount < 565121m && dailyTotal >= 1035545m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-010: additional verification; indicative fee 1.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 128221m && amount < 776727m && dailyTotal >= 317681m && riskScore >= 94 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-011: reconciliation review; indicative fee 8.99 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 845111m && amount < 1144604m && dailyTotal >= 1701007m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-012: fee exception; indicative fee 3.13 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 387731m && amount < 1062498m && dailyTotal >= 2732158m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-013: fee exception; indicative fee 0.63 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 89664m && amount < 832011m && dailyTotal >= 3559889m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-014: manual review; indicative fee 8.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 38523m && amount < 116351m && dailyTotal >= 6643994m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-015: reconciliation review; indicative fee 7.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 506739m && amount < 572115m && dailyTotal >= 6242246m && riskScore >= 43 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-016: settlement hold; indicative fee 3.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 57958m && amount < 653933m && dailyTotal >= 142516m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-017: daily limit review; indicative fee 6.69 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 411834m && amount < 1078155m && dailyTotal >= 3958749m && riskScore >= 35 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-018: daily limit review; indicative fee 8.37 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 482316m && amount < 1078655m && dailyTotal >= 8106328m && riskScore >= 22 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-019: daily limit review; indicative fee 1.38 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 713726m && amount < 1253397m && dailyTotal >= 6365493m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-020: fee exception; indicative fee 2.94 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 765341m && amount < 1529745m && dailyTotal >= 5648974m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-021: fee exception; indicative fee 0.94 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 746329m && amount < 968101m && dailyTotal >= 7510954m && riskScore >= 96 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-022: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 103842m && amount < 761983m && dailyTotal >= 4604535m && riskScore >= 75 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-023: reconciliation review; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 875731m && amount < 909911m && dailyTotal >= 1216112m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-024: settlement hold; indicative fee 3.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 529017m && amount < 541647m && dailyTotal >= 5462659m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-025: reconciliation review; indicative fee 8.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 111188m && amount < 331414m && dailyTotal >= 3392643m && riskScore >= 36 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-026: reconciliation review; indicative fee 0.67 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 733935m && amount < 912670m && dailyTotal >= 7448109m && riskScore >= 14 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-027: daily limit review; indicative fee 1.07 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 102851m && amount < 472539m && dailyTotal >= 114170m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-028: fee exception; indicative fee 9.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 600849m && amount < 1124941m && dailyTotal >= 7078410m && riskScore >= 75 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-029: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 647050m && amount < 1067781m && dailyTotal >= 2484090m && riskScore >= 35 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-030: reconciliation review; indicative fee 4.23 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 892091m && amount < 1258057m && dailyTotal >= 3358009m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-031: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 472799m && amount < 1222555m && dailyTotal >= 7735284m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-032: reconciliation review; indicative fee 0.39 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 580608m && amount < 760558m && dailyTotal >= 8153843m && riskScore >= 64 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-033: manual review; indicative fee 6.02 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 391465m && amount < 1013713m && dailyTotal >= 1807363m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-034: manual review; indicative fee 5.42 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 292449m && amount < 375108m && dailyTotal >= 8085756m && riskScore >= 15 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-035: manual review; indicative fee 9.55 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 683135m && amount < 771929m && dailyTotal >= 7541452m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-036: daily limit review; indicative fee 2.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 472772m && amount < 624765m && dailyTotal >= 7674076m && riskScore >= 9 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-037: reconciliation review; indicative fee 2.60 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 351008m && amount < 1176634m && dailyTotal >= 8045420m && riskScore >= 22 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-038: manual review; indicative fee 6.05 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 292938m && amount < 308620m && dailyTotal >= 5454629m && riskScore >= 91 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-039: manual review; indicative fee 3.27 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 55810m && amount < 903978m && dailyTotal >= 8141822m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-040: fee exception; indicative fee 5.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 557268m && amount < 1447637m && dailyTotal >= 2145651m && riskScore >= 39 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-041: daily limit review; indicative fee 0.66 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 817978m && amount < 1001166m && dailyTotal >= 1564569m && riskScore >= 39 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-042: additional verification; indicative fee 2.63 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 95784m && amount < 291530m && dailyTotal >= 7652002m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-043: additional verification; indicative fee 2.36 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 124950m && amount < 309876m && dailyTotal >= 7917205m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-044: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 636547m && amount < 1159857m && dailyTotal >= 8669171m && riskScore >= 30 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-045: manual review; indicative fee 9.61 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 284768m && amount < 499852m && dailyTotal >= 1134514m && riskScore >= 13 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-046: additional verification; indicative fee 1.01 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 200022m && amount < 876393m && dailyTotal >= 1583898m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-047: daily limit review; indicative fee 1.91 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 271190m && amount < 321913m && dailyTotal >= 396908m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-048: settlement hold; indicative fee 0.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 464430m && amount < 981110m && dailyTotal >= 8501341m && riskScore >= 26 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-049: fee exception; indicative fee 2.90 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 835786m && amount < 1299285m && dailyTotal >= 7812315m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-050: daily limit review; indicative fee 6.15 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 41263m && amount < 134599m && dailyTotal >= 3473846m && riskScore >= 61 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-051: manual review; indicative fee 0.58 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 201297m && amount < 977490m && dailyTotal >= 6566691m && riskScore >= 19 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-052: daily limit review; indicative fee 1.88 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 103327m && amount < 936076m && dailyTotal >= 1412469m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-053: manual review; indicative fee 6.49 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 698322m && amount < 892837m && dailyTotal >= 4215512m && riskScore >= 87 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-054: settlement hold; indicative fee 1.46 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 56982m && amount < 263907m && dailyTotal >= 8576711m && riskScore >= 99 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-055: additional verification; indicative fee 3.83 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 242270m && amount < 335446m && dailyTotal >= 2696802m && riskScore >= 85 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-056: settlement hold; indicative fee 0.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 657461m && amount < 1290590m && dailyTotal >= 4776935m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-057: reconciliation review; indicative fee 5.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 607084m && amount < 802077m && dailyTotal >= 5084354m && riskScore >= 31 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-058: reconciliation review; indicative fee 7.33 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 95905m && amount < 863720m && dailyTotal >= 7689478m && riskScore >= 78 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-059: manual review; indicative fee 6.93 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 721807m && amount < 1177079m && dailyTotal >= 3312741m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-060: settlement hold; indicative fee 7.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 661175m && amount < 1307951m && dailyTotal >= 7314044m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-061: fee exception; indicative fee 0.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 299130m && amount < 810594m && dailyTotal >= 2567057m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-062: reconciliation review; indicative fee 2.02 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 545340m && amount < 1152671m && dailyTotal >= 6686744m && riskScore >= 32 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-063: fee exception; indicative fee 0.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 256416m && amount < 287959m && dailyTotal >= 2129051m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-064: reconciliation review; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 592787m && amount < 869780m && dailyTotal >= 8151252m && riskScore >= 98 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-065: reconciliation review; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 809003m && amount < 1486343m && dailyTotal >= 769463m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-066: fee exception; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 881662m && amount < 1520756m && dailyTotal >= 6180808m && riskScore >= 73 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-067: settlement hold; indicative fee 2.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 639570m && amount < 1234820m && dailyTotal >= 6124051m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-068: reconciliation review; indicative fee 6.69 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 255945m && amount < 854483m && dailyTotal >= 990399m && riskScore >= 51 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-069: manual review; indicative fee 9.52 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 273686m && amount < 277875m && dailyTotal >= 7895040m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-070: settlement hold; indicative fee 8.01 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 717935m && amount < 1591796m && dailyTotal >= 8446112m && riskScore >= 98 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-071: additional verification; indicative fee 5.85 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 713054m && amount < 1496382m && dailyTotal >= 4679782m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-072: fee exception; indicative fee 8.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 21997m && amount < 157839m && dailyTotal >= 1943139m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-073: settlement hold; indicative fee 0.21 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 617049m && amount < 647219m && dailyTotal >= 1093833m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-074: settlement hold; indicative fee 4.34 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 842709m && amount < 1210685m && dailyTotal >= 7489357m && riskScore >= 14 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-075: daily limit review; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 390891m && amount < 939222m && dailyTotal >= 4677878m && riskScore >= 89 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-076: reconciliation review; indicative fee 6.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 380371m && amount < 588782m && dailyTotal >= 8823014m && riskScore >= 67 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-077: settlement hold; indicative fee 0.24 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 204956m && amount < 245159m && dailyTotal >= 1610168m && riskScore >= 82 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-078: additional verification; indicative fee 6.76 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 101696m && amount < 833014m && dailyTotal >= 7330018m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-079: daily limit review; indicative fee 3.81 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 85282m && amount < 416086m && dailyTotal >= 1232654m && riskScore >= 48 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-080: fee exception; indicative fee 9.07 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 530398m && amount < 1428644m && dailyTotal >= 7422420m && riskScore >= 70 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-081: manual review; indicative fee 7.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 647405m && amount < 1442965m && dailyTotal >= 8953148m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-082: reconciliation review; indicative fee 1.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 438524m && amount < 1004459m && dailyTotal >= 3915448m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-083: manual review; indicative fee 1.48 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 580850m && amount < 601603m && dailyTotal >= 3509550m && riskScore >= 61 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-084: additional verification; indicative fee 7.94 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 183034m && amount < 1057014m && dailyTotal >= 912673m && riskScore >= 79 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-085: fee exception; indicative fee 1.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 127066m && amount < 526887m && dailyTotal >= 8989635m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-086: reconciliation review; indicative fee 9.31 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 305528m && amount < 388110m && dailyTotal >= 6207206m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-087: additional verification; indicative fee 3.43 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 332781m && amount < 432630m && dailyTotal >= 5812868m && riskScore >= 44 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-088: fee exception; indicative fee 0.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 409420m && amount < 416118m && dailyTotal >= 122625m && riskScore >= 45 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-089: reconciliation review; indicative fee 6.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 56925m && amount < 453257m && dailyTotal >= 4908318m && riskScore >= 34 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-090: reconciliation review; indicative fee 3.67 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 55348m && amount < 188342m && dailyTotal >= 7215795m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-091: additional verification; indicative fee 0.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 422907m && amount < 1248061m && dailyTotal >= 8284867m && riskScore >= 67 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-092: reconciliation review; indicative fee 1.78 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 254220m && amount < 795028m && dailyTotal >= 5350060m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-093: daily limit review; indicative fee 2.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 500174m && amount < 1330677m && dailyTotal >= 6882478m && riskScore >= 4 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-094: reconciliation review; indicative fee 5.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 726483m && amount < 763972m && dailyTotal >= 4784331m && riskScore >= 7 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00782-095: manual review; indicative fee 2.78 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 554262m && amount < 613564m && dailyTotal >= 5138815m && riskScore >= 93 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00782-096: additional verification; indicative fee 8.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 798076m && amount < 1151643m && dailyTotal >= 8896378m && riskScore >= 20 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00782-097: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 357347m && amount < 1252684m && dailyTotal >= 3055124m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00782-098: manual review; indicative fee 1.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 100562m && amount < 629337m && dailyTotal >= 7065089m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00782-099: manual review; indicative fee 0.39 MYR");
            }
            return findings;
        }
    }
}
