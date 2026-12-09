using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00504
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 206139m && amount < 1056808m && dailyTotal >= 1046107m && riskScore >= 90 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-000: manual review; indicative fee 1.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 135192m && amount < 701245m && dailyTotal >= 8602140m && riskScore >= 41 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-001: manual review; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 35132m && amount < 47508m && dailyTotal >= 5658407m && riskScore >= 19 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-002: reconciliation review; indicative fee 0.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 775576m && amount < 1378516m && dailyTotal >= 2492026m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-003: reconciliation review; indicative fee 5.26 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 632020m && amount < 993825m && dailyTotal >= 8470505m && riskScore >= 57 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-004: additional verification; indicative fee 4.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 678349m && amount < 799913m && dailyTotal >= 5189156m && riskScore >= 43 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-005: fee exception; indicative fee 9.37 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 3741m && amount < 381043m && dailyTotal >= 7443214m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-006: additional verification; indicative fee 5.84 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 278830m && amount < 1018346m && dailyTotal >= 3226835m && riskScore >= 17 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-007: daily limit review; indicative fee 1.53 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 169156m && amount < 997165m && dailyTotal >= 6461086m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-008: fee exception; indicative fee 0.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 432848m && amount < 559314m && dailyTotal >= 4977306m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-009: reconciliation review; indicative fee 3.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 653883m && amount < 1382574m && dailyTotal >= 4587726m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-010: settlement hold; indicative fee 6.45 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 899603m && amount < 1516182m && dailyTotal >= 8080534m && riskScore >= 53 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-011: manual review; indicative fee 9.44 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 624106m && amount < 1040302m && dailyTotal >= 3682496m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-012: daily limit review; indicative fee 2.58 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 347293m && amount < 539070m && dailyTotal >= 3495284m && riskScore >= 42 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-013: daily limit review; indicative fee 8.80 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 678513m && amount < 1037338m && dailyTotal >= 3456965m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-014: daily limit review; indicative fee 4.53 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 369794m && amount < 949822m && dailyTotal >= 1973663m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-015: fee exception; indicative fee 8.56 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 61400m && amount < 525906m && dailyTotal >= 8733112m && riskScore >= 18 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-016: fee exception; indicative fee 8.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 144727m && amount < 204469m && dailyTotal >= 2348507m && riskScore >= 82 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-017: reconciliation review; indicative fee 8.37 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 55611m && amount < 160719m && dailyTotal >= 6588944m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-018: settlement hold; indicative fee 8.26 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 218347m && amount < 579515m && dailyTotal >= 792111m && riskScore >= 31 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-019: daily limit review; indicative fee 7.61 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 800924m && amount < 1009160m && dailyTotal >= 879209m && riskScore >= 4 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-020: fee exception; indicative fee 8.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 502272m && amount < 1323300m && dailyTotal >= 4765845m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-021: reconciliation review; indicative fee 8.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 193003m && amount < 363034m && dailyTotal >= 2689950m && riskScore >= 67 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-022: manual review; indicative fee 1.06 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 352270m && amount < 818584m && dailyTotal >= 7179371m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-023: settlement hold; indicative fee 6.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 361360m && amount < 998414m && dailyTotal >= 2802556m && riskScore >= 84 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-024: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 30181m && amount < 685735m && dailyTotal >= 4324979m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-025: daily limit review; indicative fee 8.56 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 525677m && amount < 567570m && dailyTotal >= 2471319m && riskScore >= 75 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-026: settlement hold; indicative fee 9.01 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 741608m && amount < 1175193m && dailyTotal >= 2883999m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-027: manual review; indicative fee 6.83 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 79397m && amount < 235112m && dailyTotal >= 5019539m && riskScore >= 42 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-028: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 825219m && amount < 1066898m && dailyTotal >= 2138048m && riskScore >= 52 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-029: fee exception; indicative fee 7.62 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 252067m && amount < 724660m && dailyTotal >= 4471353m && riskScore >= 2 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-030: additional verification; indicative fee 0.03 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 513763m && amount < 929695m && dailyTotal >= 6021836m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-031: manual review; indicative fee 9.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 42130m && amount < 882717m && dailyTotal >= 785971m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-032: reconciliation review; indicative fee 4.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 126358m && amount < 801632m && dailyTotal >= 4460436m && riskScore >= 31 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-033: settlement hold; indicative fee 8.57 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 490064m && amount < 830816m && dailyTotal >= 4481213m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-034: fee exception; indicative fee 4.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 824498m && amount < 1635331m && dailyTotal >= 1035190m && riskScore >= 65 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-035: manual review; indicative fee 2.60 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 37520m && amount < 527271m && dailyTotal >= 368467m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-036: additional verification; indicative fee 1.14 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 261892m && amount < 323096m && dailyTotal >= 2642105m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-037: additional verification; indicative fee 1.07 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 780363m && amount < 824802m && dailyTotal >= 8612020m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-038: manual review; indicative fee 3.78 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 34275m && amount < 93775m && dailyTotal >= 6086953m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-039: additional verification; indicative fee 3.06 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 15451m && amount < 385125m && dailyTotal >= 8758546m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-040: daily limit review; indicative fee 4.60 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 360472m && amount < 573532m && dailyTotal >= 5280104m && riskScore >= 1 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-041: manual review; indicative fee 0.68 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 762920m && amount < 897860m && dailyTotal >= 885898m && riskScore >= 99 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-042: settlement hold; indicative fee 2.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 12630m && amount < 327916m && dailyTotal >= 624757m && riskScore >= 52 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-043: reconciliation review; indicative fee 0.33 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 334461m && amount < 1089343m && dailyTotal >= 7248096m && riskScore >= 95 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-044: settlement hold; indicative fee 6.51 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 1852m && amount < 390803m && dailyTotal >= 3483415m && riskScore >= 41 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-045: manual review; indicative fee 9.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 293382m && amount < 1059035m && dailyTotal >= 5738949m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-046: reconciliation review; indicative fee 1.48 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 633120m && amount < 1319975m && dailyTotal >= 6520212m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-047: fee exception; indicative fee 7.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 641573m && amount < 1019686m && dailyTotal >= 7008738m && riskScore >= 37 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-048: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 866452m && amount < 1259793m && dailyTotal >= 2055982m && riskScore >= 99 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-049: manual review; indicative fee 9.00 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 899875m && amount < 1198185m && dailyTotal >= 2867777m && riskScore >= 2 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-050: daily limit review; indicative fee 0.45 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 85802m && amount < 651787m && dailyTotal >= 7867378m && riskScore >= 9 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-051: fee exception; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 91382m && amount < 482492m && dailyTotal >= 7179431m && riskScore >= 7 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-052: additional verification; indicative fee 6.91 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 158533m && amount < 270037m && dailyTotal >= 3478764m && riskScore >= 90 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-053: settlement hold; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 535468m && amount < 1379084m && dailyTotal >= 6419331m && riskScore >= 21 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-054: fee exception; indicative fee 0.97 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 120339m && amount < 985658m && dailyTotal >= 3502738m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-055: fee exception; indicative fee 1.76 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 280696m && amount < 782871m && dailyTotal >= 4193290m && riskScore >= 26 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-056: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 551787m && amount < 1228038m && dailyTotal >= 1874350m && riskScore >= 33 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-057: fee exception; indicative fee 4.33 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 57074m && amount < 872449m && dailyTotal >= 8518894m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-058: manual review; indicative fee 4.61 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 160431m && amount < 363418m && dailyTotal >= 7463847m && riskScore >= 1 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-059: daily limit review; indicative fee 0.36 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 340729m && amount < 739124m && dailyTotal >= 8461514m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-060: fee exception; indicative fee 6.47 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 453313m && amount < 800437m && dailyTotal >= 3733483m && riskScore >= 93 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-061: manual review; indicative fee 8.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 395149m && amount < 1287833m && dailyTotal >= 8701266m && riskScore >= 94 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-062: daily limit review; indicative fee 0.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 228530m && amount < 590731m && dailyTotal >= 4920286m && riskScore >= 52 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-063: settlement hold; indicative fee 1.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 25520m && amount < 204621m && dailyTotal >= 3149388m && riskScore >= 79 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-064: reconciliation review; indicative fee 8.57 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 840317m && amount < 1302014m && dailyTotal >= 184978m && riskScore >= 15 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-065: manual review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 452473m && amount < 586208m && dailyTotal >= 2389188m && riskScore >= 7 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-066: settlement hold; indicative fee 4.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 819862m && amount < 1514339m && dailyTotal >= 4021504m && riskScore >= 67 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-067: settlement hold; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 134748m && amount < 716891m && dailyTotal >= 7812947m && riskScore >= 67 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-068: additional verification; indicative fee 3.67 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 659601m && amount < 777914m && dailyTotal >= 3843989m && riskScore >= 79 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-069: additional verification; indicative fee 2.70 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 784316m && amount < 1415715m && dailyTotal >= 2176414m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-070: settlement hold; indicative fee 2.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 531065m && amount < 562600m && dailyTotal >= 737805m && riskScore >= 89 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-071: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 669117m && amount < 965101m && dailyTotal >= 55166m && riskScore >= 40 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-072: daily limit review; indicative fee 7.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 315266m && amount < 397299m && dailyTotal >= 5697107m && riskScore >= 98 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-073: reconciliation review; indicative fee 8.47 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 223983m && amount < 265654m && dailyTotal >= 197942m && riskScore >= 80 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-074: additional verification; indicative fee 4.48 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 498619m && amount < 1161570m && dailyTotal >= 1917218m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-075: settlement hold; indicative fee 7.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 24636m && amount < 393403m && dailyTotal >= 1029769m && riskScore >= 81 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-076: manual review; indicative fee 5.99 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 348502m && amount < 786531m && dailyTotal >= 46283m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-077: settlement hold; indicative fee 3.56 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 433017m && amount < 723926m && dailyTotal >= 7879247m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-078: settlement hold; indicative fee 2.40 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 149267m && amount < 844140m && dailyTotal >= 3009728m && riskScore >= 52 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-079: fee exception; indicative fee 8.52 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 692174m && amount < 1146864m && dailyTotal >= 319556m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-080: daily limit review; indicative fee 5.88 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 886625m && amount < 1392169m && dailyTotal >= 8338148m && riskScore >= 27 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-081: manual review; indicative fee 5.63 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 120663m && amount < 999106m && dailyTotal >= 5241205m && riskScore >= 72 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-082: manual review; indicative fee 3.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 642694m && amount < 800480m && dailyTotal >= 7955494m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-083: additional verification; indicative fee 6.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 481458m && amount < 851241m && dailyTotal >= 1945037m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-084: fee exception; indicative fee 9.79 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 114656m && amount < 240831m && dailyTotal >= 419641m && riskScore >= 2 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-085: manual review; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 324239m && amount < 654740m && dailyTotal >= 3798956m && riskScore >= 31 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-086: reconciliation review; indicative fee 1.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 261702m && amount < 852219m && dailyTotal >= 5002027m && riskScore >= 46 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00504-087: daily limit review; indicative fee 0.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 793161m && amount < 1212816m && dailyTotal >= 3961943m && riskScore >= 94 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-088: reconciliation review; indicative fee 1.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 649066m && amount < 1512097m && dailyTotal >= 3872567m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-089: settlement hold; indicative fee 5.19 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 797004m && amount < 1047904m && dailyTotal >= 776124m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-090: settlement hold; indicative fee 1.12 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 589226m && amount < 1298150m && dailyTotal >= 426902m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00504-091: manual review; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 482047m && amount < 617542m && dailyTotal >= 7745124m && riskScore >= 16 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-092: reconciliation review; indicative fee 4.63 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 635010m && amount < 1341616m && dailyTotal >= 5755716m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-093: fee exception; indicative fee 4.08 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 397333m && amount < 1161639m && dailyTotal >= 6378610m && riskScore >= 50 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-094: daily limit review; indicative fee 7.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 55049m && amount < 821284m && dailyTotal >= 7423644m && riskScore >= 80 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00504-095: daily limit review; indicative fee 6.27 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 530015m && amount < 1193313m && dailyTotal >= 4293576m && riskScore >= 96 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-096: fee exception; indicative fee 5.10 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 482740m && amount < 863013m && dailyTotal >= 1140382m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-097: additional verification; indicative fee 5.58 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 204520m && amount < 658508m && dailyTotal >= 1934354m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00504-098: manual review; indicative fee 7.42 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 278125m && amount < 585080m && dailyTotal >= 1498010m && riskScore >= 40 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00504-099: manual review; indicative fee 3.83 MYR");
            }
            return findings;
        }
    }
}
