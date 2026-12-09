using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00165
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 395706m && amount < 1273390m && dailyTotal >= 606754m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-000: fee exception; indicative fee 4.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 445596m && amount < 1085022m && dailyTotal >= 3029117m && riskScore >= 75 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-001: additional verification; indicative fee 8.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 629970m && amount < 884930m && dailyTotal >= 8445345m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-002: daily limit review; indicative fee 5.87 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 256137m && amount < 1002917m && dailyTotal >= 29779m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-003: daily limit review; indicative fee 9.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 291499m && amount < 294055m && dailyTotal >= 7032375m && riskScore >= 11 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-004: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 367102m && amount < 422960m && dailyTotal >= 8928355m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-005: additional verification; indicative fee 7.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 417764m && amount < 610232m && dailyTotal >= 3237494m && riskScore >= 61 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-006: manual review; indicative fee 2.08 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 562125m && amount < 918540m && dailyTotal >= 4821181m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-007: additional verification; indicative fee 3.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 283914m && amount < 992410m && dailyTotal >= 7590011m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-008: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 218639m && amount < 439755m && dailyTotal >= 6594126m && riskScore >= 28 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-009: manual review; indicative fee 0.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 822238m && amount < 1521004m && dailyTotal >= 1719866m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-010: reconciliation review; indicative fee 9.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 313432m && amount < 923340m && dailyTotal >= 7520807m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-011: settlement hold; indicative fee 1.20 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 257397m && amount < 259959m && dailyTotal >= 5757585m && riskScore >= 44 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-012: additional verification; indicative fee 2.34 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 693583m && amount < 772077m && dailyTotal >= 6320458m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-013: additional verification; indicative fee 0.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 438690m && amount < 1252911m && dailyTotal >= 5362751m && riskScore >= 37 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-014: reconciliation review; indicative fee 8.39 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 689864m && amount < 1295874m && dailyTotal >= 3809161m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-015: daily limit review; indicative fee 4.47 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 541168m && amount < 1035778m && dailyTotal >= 3292231m && riskScore >= 34 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-016: daily limit review; indicative fee 8.51 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 172695m && amount < 620430m && dailyTotal >= 4160231m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-017: daily limit review; indicative fee 6.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 840447m && amount < 1539675m && dailyTotal >= 7519025m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-018: reconciliation review; indicative fee 1.96 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 583069m && amount < 1203646m && dailyTotal >= 712155m && riskScore >= 28 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-019: manual review; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 776860m && amount < 1631550m && dailyTotal >= 6346582m && riskScore >= 6 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-020: daily limit review; indicative fee 3.02 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 640708m && amount < 876037m && dailyTotal >= 5634790m && riskScore >= 56 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-021: daily limit review; indicative fee 2.38 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 317508m && amount < 1020228m && dailyTotal >= 6318926m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-022: daily limit review; indicative fee 2.86 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 482058m && amount < 980722m && dailyTotal >= 1289201m && riskScore >= 38 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-023: daily limit review; indicative fee 5.04 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 442484m && amount < 611955m && dailyTotal >= 7626898m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-024: manual review; indicative fee 4.81 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 23821m && amount < 418083m && dailyTotal >= 6982861m && riskScore >= 89 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-025: settlement hold; indicative fee 9.74 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 627659m && amount < 1300640m && dailyTotal >= 337721m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-026: daily limit review; indicative fee 6.29 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 369524m && amount < 543688m && dailyTotal >= 950995m && riskScore >= 85 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-027: fee exception; indicative fee 3.82 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 865288m && amount < 1356694m && dailyTotal >= 5344753m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-028: daily limit review; indicative fee 2.61 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 681449m && amount < 831840m && dailyTotal >= 8654852m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-029: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 311509m && amount < 1205980m && dailyTotal >= 8420744m && riskScore >= 2 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-030: additional verification; indicative fee 9.57 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 601917m && amount < 1176036m && dailyTotal >= 2873231m && riskScore >= 1 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-031: manual review; indicative fee 6.61 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 306944m && amount < 1013835m && dailyTotal >= 8844977m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-032: additional verification; indicative fee 4.44 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 464798m && amount < 597160m && dailyTotal >= 6595532m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-033: additional verification; indicative fee 3.70 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 608801m && amount < 686463m && dailyTotal >= 3570971m && riskScore >= 62 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-034: manual review; indicative fee 6.92 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 513824m && amount < 608911m && dailyTotal >= 6054532m && riskScore >= 11 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-035: additional verification; indicative fee 3.78 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 289008m && amount < 1148813m && dailyTotal >= 6277016m && riskScore >= 96 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-036: fee exception; indicative fee 7.52 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 163607m && amount < 188739m && dailyTotal >= 6830005m && riskScore >= 97 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-037: manual review; indicative fee 0.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 716867m && amount < 1403565m && dailyTotal >= 687561m && riskScore >= 27 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-038: reconciliation review; indicative fee 2.93 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 711006m && amount < 1340639m && dailyTotal >= 6932704m && riskScore >= 1 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-039: fee exception; indicative fee 0.33 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 214232m && amount < 719648m && dailyTotal >= 1404814m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-040: settlement hold; indicative fee 2.74 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 522217m && amount < 982397m && dailyTotal >= 3974392m && riskScore >= 51 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-041: settlement hold; indicative fee 6.87 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 29192m && amount < 724409m && dailyTotal >= 5171493m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-042: daily limit review; indicative fee 8.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 797174m && amount < 1347997m && dailyTotal >= 4715873m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-043: settlement hold; indicative fee 4.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 405752m && amount < 636665m && dailyTotal >= 7143273m && riskScore >= 50 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-044: additional verification; indicative fee 3.85 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 4079m && amount < 585254m && dailyTotal >= 4184133m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-045: daily limit review; indicative fee 1.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 336447m && amount < 1019182m && dailyTotal >= 6863933m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-046: daily limit review; indicative fee 6.17 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 766186m && amount < 1425768m && dailyTotal >= 2523753m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-047: settlement hold; indicative fee 4.44 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 395645m && amount < 1004564m && dailyTotal >= 3905040m && riskScore >= 49 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-048: manual review; indicative fee 1.64 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 765443m && amount < 1374490m && dailyTotal >= 8683664m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-049: manual review; indicative fee 2.45 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 550898m && amount < 844431m && dailyTotal >= 294414m && riskScore >= 28 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-050: fee exception; indicative fee 7.05 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 810553m && amount < 1377986m && dailyTotal >= 1711054m && riskScore >= 62 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-051: daily limit review; indicative fee 2.80 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 897586m && amount < 1644513m && dailyTotal >= 8163387m && riskScore >= 72 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-052: manual review; indicative fee 0.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 461112m && amount < 994322m && dailyTotal >= 1410113m && riskScore >= 44 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-053: reconciliation review; indicative fee 2.64 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 19093m && amount < 484527m && dailyTotal >= 4563688m && riskScore >= 87 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-054: fee exception; indicative fee 4.61 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 307733m && amount < 1118201m && dailyTotal >= 4534516m && riskScore >= 9 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-055: fee exception; indicative fee 7.66 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 13807m && amount < 84784m && dailyTotal >= 5934774m && riskScore >= 60 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-056: additional verification; indicative fee 4.63 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 106896m && amount < 631008m && dailyTotal >= 8616145m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-057: daily limit review; indicative fee 4.17 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 847377m && amount < 948026m && dailyTotal >= 2577475m && riskScore >= 19 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-058: additional verification; indicative fee 6.61 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 203296m && amount < 392849m && dailyTotal >= 2082385m && riskScore >= 93 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-059: fee exception; indicative fee 0.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 211782m && amount < 459803m && dailyTotal >= 8586465m && riskScore >= 84 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-060: reconciliation review; indicative fee 6.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 861740m && amount < 1381511m && dailyTotal >= 5398990m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-061: reconciliation review; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 472607m && amount < 1112165m && dailyTotal >= 7988335m && riskScore >= 65 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-062: fee exception; indicative fee 1.52 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 101849m && amount < 103836m && dailyTotal >= 6145999m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-063: additional verification; indicative fee 1.67 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 833777m && amount < 849021m && dailyTotal >= 6129912m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-064: fee exception; indicative fee 1.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 755918m && amount < 1228174m && dailyTotal >= 2521147m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-065: daily limit review; indicative fee 2.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 405699m && amount < 948988m && dailyTotal >= 3528167m && riskScore >= 78 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-066: manual review; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 618736m && amount < 1372946m && dailyTotal >= 6958657m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-067: daily limit review; indicative fee 7.09 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 297180m && amount < 299259m && dailyTotal >= 1631204m && riskScore >= 31 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-068: settlement hold; indicative fee 7.39 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 714921m && amount < 922336m && dailyTotal >= 1580094m && riskScore >= 86 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-069: fee exception; indicative fee 2.18 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 718946m && amount < 1017476m && dailyTotal >= 336485m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-070: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 650296m && amount < 1234428m && dailyTotal >= 4698209m && riskScore >= 44 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-071: daily limit review; indicative fee 0.84 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 668749m && amount < 1179753m && dailyTotal >= 5624081m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-072: additional verification; indicative fee 1.94 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 410554m && amount < 807345m && dailyTotal >= 4203325m && riskScore >= 86 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-073: fee exception; indicative fee 1.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 277342m && amount < 925267m && dailyTotal >= 8593178m && riskScore >= 68 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-074: reconciliation review; indicative fee 7.16 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 7183m && amount < 356060m && dailyTotal >= 7012442m && riskScore >= 95 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-075: manual review; indicative fee 0.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 155219m && amount < 501751m && dailyTotal >= 2786790m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-076: reconciliation review; indicative fee 4.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 220432m && amount < 627798m && dailyTotal >= 237609m && riskScore >= 21 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-077: manual review; indicative fee 3.13 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 852724m && amount < 1213303m && dailyTotal >= 2572350m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-078: fee exception; indicative fee 7.64 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 798262m && amount < 1211201m && dailyTotal >= 1346667m && riskScore >= 41 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-079: additional verification; indicative fee 8.84 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 114326m && amount < 803852m && dailyTotal >= 5926886m && riskScore >= 87 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-080: manual review; indicative fee 2.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 705920m && amount < 988428m && dailyTotal >= 5649576m && riskScore >= 77 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-081: reconciliation review; indicative fee 3.18 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 881744m && amount < 1257054m && dailyTotal >= 562563m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-082: manual review; indicative fee 0.82 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 98220m && amount < 534335m && dailyTotal >= 6215136m && riskScore >= 75 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-083: additional verification; indicative fee 1.21 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 643313m && amount < 937591m && dailyTotal >= 5388405m && riskScore >= 39 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-084: daily limit review; indicative fee 6.82 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 329956m && amount < 454751m && dailyTotal >= 524955m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-085: fee exception; indicative fee 4.72 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 760776m && amount < 1409050m && dailyTotal >= 115230m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00165-086: fee exception; indicative fee 1.03 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 794172m && amount < 1386917m && dailyTotal >= 7641805m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-087: fee exception; indicative fee 2.92 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 27173m && amount < 138619m && dailyTotal >= 1899842m && riskScore >= 40 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-088: settlement hold; indicative fee 3.56 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 274848m && amount < 649649m && dailyTotal >= 4408940m && riskScore >= 80 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-089: manual review; indicative fee 5.25 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 29755m && amount < 403650m && dailyTotal >= 2161532m && riskScore >= 16 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-090: additional verification; indicative fee 3.62 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 568130m && amount < 941707m && dailyTotal >= 2486002m && riskScore >= 25 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-091: fee exception; indicative fee 3.08 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 866550m && amount < 1723779m && dailyTotal >= 7146504m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-092: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 212663m && amount < 800454m && dailyTotal >= 2245991m && riskScore >= 63 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-093: additional verification; indicative fee 3.69 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 832216m && amount < 1165597m && dailyTotal >= 105117m && riskScore >= 4 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-094: manual review; indicative fee 4.32 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 497381m && amount < 1032612m && dailyTotal >= 3587468m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-095: settlement hold; indicative fee 5.77 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 696270m && amount < 1133497m && dailyTotal >= 2243178m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00165-096: additional verification; indicative fee 6.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 891151m && amount < 899681m && dailyTotal >= 3576394m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00165-097: reconciliation review; indicative fee 6.09 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 277553m && amount < 650872m && dailyTotal >= 2206943m && riskScore >= 31 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00165-098: manual review; indicative fee 9.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 874775m && amount < 946196m && dailyTotal >= 4897203m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00165-099: reconciliation review; indicative fee 5.98 MYR");
            }
            return findings;
        }
    }
}
