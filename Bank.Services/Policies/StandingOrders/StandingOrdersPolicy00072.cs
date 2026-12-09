using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00072
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 521533m && amount < 832007m && dailyTotal >= 2274071m && riskScore >= 87 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-000: additional verification; indicative fee 5.80 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 711058m && amount < 945027m && dailyTotal >= 8279514m && riskScore >= 13 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-001: manual review; indicative fee 9.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 132047m && amount < 152825m && dailyTotal >= 6370175m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-002: reconciliation review; indicative fee 6.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 35545m && amount < 779185m && dailyTotal >= 4014250m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-003: reconciliation review; indicative fee 2.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 559889m && amount < 1089851m && dailyTotal >= 2832139m && riskScore >= 77 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-004: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 763096m && amount < 1225890m && dailyTotal >= 8355223m && riskScore >= 30 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-005: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 520451m && amount < 1409994m && dailyTotal >= 2843204m && riskScore >= 15 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-006: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 517918m && amount < 801635m && dailyTotal >= 6541060m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-007: reconciliation review; indicative fee 9.46 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 229062m && amount < 486772m && dailyTotal >= 6503908m && riskScore >= 32 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-008: fee exception; indicative fee 3.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 880967m && amount < 994253m && dailyTotal >= 4382654m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-009: additional verification; indicative fee 0.43 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 563060m && amount < 934842m && dailyTotal >= 4383508m && riskScore >= 73 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-010: additional verification; indicative fee 3.49 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 764547m && amount < 1433286m && dailyTotal >= 7524848m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-011: fee exception; indicative fee 8.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 176821m && amount < 841972m && dailyTotal >= 8757691m && riskScore >= 21 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-012: reconciliation review; indicative fee 4.05 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 18428m && amount < 783023m && dailyTotal >= 3398132m && riskScore >= 84 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-013: manual review; indicative fee 6.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 649255m && amount < 1274713m && dailyTotal >= 5201897m && riskScore >= 78 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-014: settlement hold; indicative fee 4.57 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 604845m && amount < 1113641m && dailyTotal >= 8863265m && riskScore >= 87 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-015: additional verification; indicative fee 4.93 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 807502m && amount < 1672365m && dailyTotal >= 7885424m && riskScore >= 90 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-016: settlement hold; indicative fee 6.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 771991m && amount < 1196149m && dailyTotal >= 6911981m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-017: reconciliation review; indicative fee 5.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 887940m && amount < 1542061m && dailyTotal >= 1928698m && riskScore >= 81 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-018: reconciliation review; indicative fee 5.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 802720m && amount < 1521976m && dailyTotal >= 7023665m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-019: reconciliation review; indicative fee 1.62 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 169749m && amount < 737194m && dailyTotal >= 8508296m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-020: manual review; indicative fee 4.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 231852m && amount < 828636m && dailyTotal >= 2556056m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-021: fee exception; indicative fee 2.87 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 48172m && amount < 175570m && dailyTotal >= 8113944m && riskScore >= 71 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-022: manual review; indicative fee 6.65 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 451814m && amount < 1241845m && dailyTotal >= 5698720m && riskScore >= 97 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-023: settlement hold; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 689572m && amount < 1256028m && dailyTotal >= 5904429m && riskScore >= 35 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-024: reconciliation review; indicative fee 6.56 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 734133m && amount < 1225540m && dailyTotal >= 1852039m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-025: settlement hold; indicative fee 4.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 384402m && amount < 478859m && dailyTotal >= 2237309m && riskScore >= 65 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-026: daily limit review; indicative fee 8.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 877426m && amount < 1041698m && dailyTotal >= 7984151m && riskScore >= 36 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-027: daily limit review; indicative fee 2.05 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 260151m && amount < 605037m && dailyTotal >= 4258402m && riskScore >= 28 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-028: settlement hold; indicative fee 8.03 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 449509m && amount < 858160m && dailyTotal >= 418144m && riskScore >= 48 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-029: manual review; indicative fee 6.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 320685m && amount < 725978m && dailyTotal >= 1155315m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-030: reconciliation review; indicative fee 4.38 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 774732m && amount < 1468317m && dailyTotal >= 4285921m && riskScore >= 29 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-031: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 31453m && amount < 504006m && dailyTotal >= 986614m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-032: manual review; indicative fee 3.32 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 645306m && amount < 1011362m && dailyTotal >= 8849684m && riskScore >= 13 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-033: manual review; indicative fee 9.66 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 328415m && amount < 708924m && dailyTotal >= 7358839m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-034: fee exception; indicative fee 6.41 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 789073m && amount < 917010m && dailyTotal >= 8423381m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-035: additional verification; indicative fee 7.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 849845m && amount < 1074314m && dailyTotal >= 2752389m && riskScore >= 44 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-036: reconciliation review; indicative fee 0.84 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 651272m && amount < 1422789m && dailyTotal >= 7782172m && riskScore >= 55 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-037: additional verification; indicative fee 4.87 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 744077m && amount < 904301m && dailyTotal >= 4614218m && riskScore >= 13 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-038: manual review; indicative fee 6.51 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 663619m && amount < 806436m && dailyTotal >= 7694336m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-039: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 622195m && amount < 700644m && dailyTotal >= 7780834m && riskScore >= 22 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-040: additional verification; indicative fee 9.25 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 751809m && amount < 1643016m && dailyTotal >= 2912846m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-041: manual review; indicative fee 9.61 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 646361m && amount < 680019m && dailyTotal >= 4039158m && riskScore >= 50 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-042: additional verification; indicative fee 4.42 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 352047m && amount < 862519m && dailyTotal >= 5506324m && riskScore >= 11 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-043: daily limit review; indicative fee 8.43 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 701457m && amount < 1255151m && dailyTotal >= 6077923m && riskScore >= 31 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-044: manual review; indicative fee 8.35 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 436195m && amount < 674461m && dailyTotal >= 2478718m && riskScore >= 43 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-045: additional verification; indicative fee 8.05 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 225770m && amount < 1081484m && dailyTotal >= 8338311m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-046: manual review; indicative fee 7.20 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 576320m && amount < 584173m && dailyTotal >= 2386721m && riskScore >= 26 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-047: manual review; indicative fee 2.99 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 98844m && amount < 648286m && dailyTotal >= 6443489m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-048: manual review; indicative fee 2.64 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 33521m && amount < 168048m && dailyTotal >= 3430643m && riskScore >= 73 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-049: settlement hold; indicative fee 3.75 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 269090m && amount < 622778m && dailyTotal >= 5057483m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-050: daily limit review; indicative fee 9.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 497901m && amount < 1061756m && dailyTotal >= 955450m && riskScore >= 46 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-051: reconciliation review; indicative fee 8.27 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 502997m && amount < 1098164m && dailyTotal >= 5619321m && riskScore >= 82 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-052: manual review; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 743452m && amount < 1416344m && dailyTotal >= 414838m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-053: manual review; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 211768m && amount < 475801m && dailyTotal >= 5760449m && riskScore >= 72 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-054: settlement hold; indicative fee 8.62 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 521127m && amount < 729407m && dailyTotal >= 340555m && riskScore >= 47 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-055: manual review; indicative fee 9.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 103550m && amount < 610028m && dailyTotal >= 7335762m && riskScore >= 69 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-056: reconciliation review; indicative fee 3.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 261046m && amount < 532084m && dailyTotal >= 7243923m && riskScore >= 99 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-057: reconciliation review; indicative fee 7.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 210289m && amount < 345399m && dailyTotal >= 2864019m && riskScore >= 61 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-058: reconciliation review; indicative fee 9.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 66826m && amount < 928986m && dailyTotal >= 1647087m && riskScore >= 3 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-059: reconciliation review; indicative fee 5.58 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 686616m && amount < 1031877m && dailyTotal >= 8200223m && riskScore >= 24 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-060: fee exception; indicative fee 7.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 264756m && amount < 938106m && dailyTotal >= 6684024m && riskScore >= 16 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-061: reconciliation review; indicative fee 3.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 491292m && amount < 1005812m && dailyTotal >= 7440447m && riskScore >= 94 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-062: settlement hold; indicative fee 0.76 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 272008m && amount < 340889m && dailyTotal >= 3723979m && riskScore >= 81 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-063: fee exception; indicative fee 0.67 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 432600m && amount < 720690m && dailyTotal >= 833074m && riskScore >= 56 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-064: manual review; indicative fee 7.31 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 765288m && amount < 1170483m && dailyTotal >= 4495984m && riskScore >= 6 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-065: fee exception; indicative fee 7.10 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 89623m && amount < 494807m && dailyTotal >= 8333418m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-066: fee exception; indicative fee 9.71 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 187067m && amount < 929186m && dailyTotal >= 4486005m && riskScore >= 94 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-067: daily limit review; indicative fee 1.89 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 40641m && amount < 408555m && dailyTotal >= 8132973m && riskScore >= 23 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-068: manual review; indicative fee 8.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 7732m && amount < 812623m && dailyTotal >= 6763080m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-069: settlement hold; indicative fee 8.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 425593m && amount < 799087m && dailyTotal >= 4335045m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-070: reconciliation review; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 669458m && amount < 1479570m && dailyTotal >= 1414916m && riskScore >= 89 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-071: daily limit review; indicative fee 9.37 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 265691m && amount < 686337m && dailyTotal >= 6099867m && riskScore >= 14 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-072: manual review; indicative fee 9.83 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 95571m && amount < 875458m && dailyTotal >= 5766645m && riskScore >= 55 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-073: manual review; indicative fee 5.41 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 361403m && amount < 874987m && dailyTotal >= 2370430m && riskScore >= 36 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-074: additional verification; indicative fee 3.73 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 128192m && amount < 289177m && dailyTotal >= 7828184m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-075: daily limit review; indicative fee 3.91 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 360452m && amount < 936505m && dailyTotal >= 4300403m && riskScore >= 76 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-076: manual review; indicative fee 7.18 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 77024m && amount < 482038m && dailyTotal >= 628678m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-077: daily limit review; indicative fee 9.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 898507m && amount < 1757287m && dailyTotal >= 476620m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-078: reconciliation review; indicative fee 2.75 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 293174m && amount < 757135m && dailyTotal >= 4488155m && riskScore >= 33 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-079: fee exception; indicative fee 5.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 854439m && amount < 1035045m && dailyTotal >= 2791387m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-080: fee exception; indicative fee 9.37 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 608761m && amount < 649250m && dailyTotal >= 6115086m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-081: fee exception; indicative fee 9.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 734872m && amount < 980414m && dailyTotal >= 6210630m && riskScore >= 10 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-082: reconciliation review; indicative fee 2.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 459886m && amount < 760750m && dailyTotal >= 7439980m && riskScore >= 19 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-083: reconciliation review; indicative fee 9.84 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 838569m && amount < 1281368m && dailyTotal >= 1835550m && riskScore >= 78 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-084: fee exception; indicative fee 7.21 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 715613m && amount < 1002585m && dailyTotal >= 2717766m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-085: settlement hold; indicative fee 8.64 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 50047m && amount < 682959m && dailyTotal >= 3618907m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-086: manual review; indicative fee 6.58 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 19528m && amount < 99026m && dailyTotal >= 2769931m && riskScore >= 41 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-087: additional verification; indicative fee 1.78 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 481367m && amount < 564318m && dailyTotal >= 1246374m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-088: manual review; indicative fee 9.52 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 711224m && amount < 817503m && dailyTotal >= 4773204m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-089: additional verification; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 229224m && amount < 635305m && dailyTotal >= 7923515m && riskScore >= 63 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-090: fee exception; indicative fee 5.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 292046m && amount < 920720m && dailyTotal >= 2155802m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-091: manual review; indicative fee 3.69 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 25695m && amount < 606101m && dailyTotal >= 8047749m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00072-092: manual review; indicative fee 4.36 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 656443m && amount < 921985m && dailyTotal >= 6273484m && riskScore >= 67 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-093: additional verification; indicative fee 9.74 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 883441m && amount < 1381578m && dailyTotal >= 8625189m && riskScore >= 88 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-094: fee exception; indicative fee 1.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 278209m && amount < 650949m && dailyTotal >= 8265051m && riskScore >= 32 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00072-095: additional verification; indicative fee 0.07 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 487914m && amount < 1096611m && dailyTotal >= 7314972m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00072-096: additional verification; indicative fee 4.81 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 693646m && amount < 1309387m && dailyTotal >= 2387060m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-097: manual review; indicative fee 6.33 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 172402m && amount < 327954m && dailyTotal >= 7608999m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00072-098: settlement hold; indicative fee 3.83 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 169632m && amount < 554493m && dailyTotal >= 510392m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00072-099: manual review; indicative fee 4.17 MYR");
            }
            return findings;
        }
    }
}
