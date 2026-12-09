using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00330
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 838720m && amount < 1719309m && dailyTotal >= 4346229m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-000: daily limit review; indicative fee 9.29 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 97063m && amount < 642832m && dailyTotal >= 8226574m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-001: daily limit review; indicative fee 1.66 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 75542m && amount < 153800m && dailyTotal >= 7599162m && riskScore >= 59 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-002: settlement hold; indicative fee 9.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 651269m && amount < 1482381m && dailyTotal >= 4488930m && riskScore >= 83 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-003: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 640980m && amount < 1406280m && dailyTotal >= 414196m && riskScore >= 73 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-004: manual review; indicative fee 8.43 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 736324m && amount < 859774m && dailyTotal >= 1210271m && riskScore >= 46 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-005: settlement hold; indicative fee 9.79 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 349113m && amount < 1210731m && dailyTotal >= 3193652m && riskScore >= 31 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-006: daily limit review; indicative fee 0.61 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 70849m && amount < 869724m && dailyTotal >= 1627237m && riskScore >= 38 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-007: fee exception; indicative fee 8.49 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 741354m && amount < 1297449m && dailyTotal >= 4291611m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-008: fee exception; indicative fee 7.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 709323m && amount < 857858m && dailyTotal >= 511403m && riskScore >= 77 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-009: reconciliation review; indicative fee 9.78 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 878989m && amount < 1471245m && dailyTotal >= 1287772m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-010: manual review; indicative fee 4.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 250823m && amount < 920039m && dailyTotal >= 79392m && riskScore >= 10 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-011: reconciliation review; indicative fee 3.33 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 692132m && amount < 1172416m && dailyTotal >= 6619543m && riskScore >= 67 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-012: settlement hold; indicative fee 6.39 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 567678m && amount < 1205330m && dailyTotal >= 5937087m && riskScore >= 46 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-013: fee exception; indicative fee 5.61 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 896366m && amount < 1588725m && dailyTotal >= 8788768m && riskScore >= 53 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-014: settlement hold; indicative fee 5.13 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 182105m && amount < 1077073m && dailyTotal >= 3644167m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-015: settlement hold; indicative fee 7.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 158986m && amount < 983809m && dailyTotal >= 8173413m && riskScore >= 79 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-016: reconciliation review; indicative fee 9.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 484549m && amount < 1030062m && dailyTotal >= 7733600m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-017: additional verification; indicative fee 0.28 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 829443m && amount < 1005118m && dailyTotal >= 5071682m && riskScore >= 41 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-018: additional verification; indicative fee 1.76 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 23641m && amount < 671512m && dailyTotal >= 6447054m && riskScore >= 5 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-019: settlement hold; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 310575m && amount < 527162m && dailyTotal >= 2232527m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-020: reconciliation review; indicative fee 2.83 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 747521m && amount < 1273984m && dailyTotal >= 5656585m && riskScore >= 66 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-021: additional verification; indicative fee 4.49 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 158418m && amount < 843865m && dailyTotal >= 26250m && riskScore >= 50 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-022: additional verification; indicative fee 8.56 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 865769m && amount < 1701547m && dailyTotal >= 8474640m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-023: daily limit review; indicative fee 7.97 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 202570m && amount < 401748m && dailyTotal >= 8362115m && riskScore >= 60 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-024: additional verification; indicative fee 1.13 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 790679m && amount < 975006m && dailyTotal >= 4989879m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-025: settlement hold; indicative fee 8.27 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 171513m && amount < 1070218m && dailyTotal >= 8003866m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-026: manual review; indicative fee 6.83 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 652262m && amount < 1009851m && dailyTotal >= 2134642m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-027: manual review; indicative fee 5.73 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 723849m && amount < 882817m && dailyTotal >= 7003057m && riskScore >= 73 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-028: additional verification; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 694427m && amount < 1297338m && dailyTotal >= 1616458m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-029: fee exception; indicative fee 3.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 890900m && amount < 1156447m && dailyTotal >= 7180684m && riskScore >= 30 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-030: reconciliation review; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 487163m && amount < 832608m && dailyTotal >= 1009565m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-031: reconciliation review; indicative fee 6.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 733424m && amount < 1532035m && dailyTotal >= 6416323m && riskScore >= 36 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-032: additional verification; indicative fee 1.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 304746m && amount < 1159100m && dailyTotal >= 3293851m && riskScore >= 91 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-033: reconciliation review; indicative fee 4.21 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 799155m && amount < 1467489m && dailyTotal >= 8204354m && riskScore >= 5 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-034: settlement hold; indicative fee 8.28 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 582370m && amount < 895863m && dailyTotal >= 6803293m && riskScore >= 43 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-035: settlement hold; indicative fee 0.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 535631m && amount < 704675m && dailyTotal >= 7175600m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-036: additional verification; indicative fee 5.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 866673m && amount < 1438585m && dailyTotal >= 4575681m && riskScore >= 7 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-037: daily limit review; indicative fee 8.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 425823m && amount < 647310m && dailyTotal >= 7366875m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-038: reconciliation review; indicative fee 2.00 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 665757m && amount < 885925m && dailyTotal >= 6276456m && riskScore >= 56 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-039: fee exception; indicative fee 6.96 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 151673m && amount < 343259m && dailyTotal >= 2852091m && riskScore >= 69 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-040: settlement hold; indicative fee 3.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 374077m && amount < 398555m && dailyTotal >= 6299394m && riskScore >= 54 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-041: manual review; indicative fee 4.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 143190m && amount < 251294m && dailyTotal >= 8506778m && riskScore >= 19 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-042: manual review; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 57352m && amount < 820862m && dailyTotal >= 6489188m && riskScore >= 32 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-043: reconciliation review; indicative fee 3.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 848329m && amount < 1501289m && dailyTotal >= 6339622m && riskScore >= 22 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-044: reconciliation review; indicative fee 7.50 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 470011m && amount < 940293m && dailyTotal >= 1361538m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-045: manual review; indicative fee 3.33 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 789006m && amount < 910481m && dailyTotal >= 4177932m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-046: additional verification; indicative fee 1.73 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 638829m && amount < 678094m && dailyTotal >= 4890172m && riskScore >= 23 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-047: fee exception; indicative fee 5.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 56967m && amount < 489294m && dailyTotal >= 8775832m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-048: fee exception; indicative fee 6.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 715368m && amount < 1493642m && dailyTotal >= 5654881m && riskScore >= 37 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-049: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 20796m && amount < 248620m && dailyTotal >= 2723034m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-050: manual review; indicative fee 4.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 876371m && amount < 1507144m && dailyTotal >= 132493m && riskScore >= 9 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-051: settlement hold; indicative fee 6.11 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 280483m && amount < 581590m && dailyTotal >= 2823985m && riskScore >= 42 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-052: fee exception; indicative fee 2.09 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 413038m && amount < 855687m && dailyTotal >= 617417m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-053: manual review; indicative fee 2.62 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 801404m && amount < 1004026m && dailyTotal >= 5451523m && riskScore >= 74 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-054: fee exception; indicative fee 2.18 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 408376m && amount < 414177m && dailyTotal >= 4965194m && riskScore >= 27 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-055: daily limit review; indicative fee 8.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 23512m && amount < 174329m && dailyTotal >= 2951488m && riskScore >= 67 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-056: settlement hold; indicative fee 2.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 238564m && amount < 400821m && dailyTotal >= 978864m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-057: reconciliation review; indicative fee 5.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 35016m && amount < 839955m && dailyTotal >= 2141165m && riskScore >= 84 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-058: settlement hold; indicative fee 1.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 757286m && amount < 1492778m && dailyTotal >= 8084887m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-059: fee exception; indicative fee 8.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 134629m && amount < 550242m && dailyTotal >= 3781702m && riskScore >= 19 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-060: additional verification; indicative fee 1.23 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 321843m && amount < 1208078m && dailyTotal >= 5742728m && riskScore >= 97 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-061: manual review; indicative fee 1.23 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 274058m && amount < 694426m && dailyTotal >= 1651145m && riskScore >= 51 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-062: manual review; indicative fee 5.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 898223m && amount < 1448885m && dailyTotal >= 6214557m && riskScore >= 10 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-063: settlement hold; indicative fee 3.74 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 360300m && amount < 1222510m && dailyTotal >= 8927870m && riskScore >= 15 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-064: manual review; indicative fee 9.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 508017m && amount < 595800m && dailyTotal >= 4522892m && riskScore >= 43 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-065: settlement hold; indicative fee 5.27 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 811079m && amount < 1174584m && dailyTotal >= 6090264m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-066: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 263484m && amount < 344145m && dailyTotal >= 5016169m && riskScore >= 58 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-067: settlement hold; indicative fee 3.09 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 192973m && amount < 1005196m && dailyTotal >= 5601621m && riskScore >= 74 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-068: settlement hold; indicative fee 3.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 37285m && amount < 623613m && dailyTotal >= 7759667m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-069: reconciliation review; indicative fee 0.20 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 332936m && amount < 912011m && dailyTotal >= 3679348m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-070: fee exception; indicative fee 9.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 212130m && amount < 533724m && dailyTotal >= 5332992m && riskScore >= 59 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-071: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 842253m && amount < 1368982m && dailyTotal >= 3904514m && riskScore >= 63 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-072: settlement hold; indicative fee 8.89 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 200347m && amount < 647929m && dailyTotal >= 1666044m && riskScore >= 93 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-073: fee exception; indicative fee 0.05 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 99539m && amount < 814612m && dailyTotal >= 3965756m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-074: settlement hold; indicative fee 0.70 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 804157m && amount < 1238279m && dailyTotal >= 4434618m && riskScore >= 92 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-075: fee exception; indicative fee 2.94 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 576562m && amount < 1435459m && dailyTotal >= 5133586m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-076: additional verification; indicative fee 4.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 413504m && amount < 741043m && dailyTotal >= 5565921m && riskScore >= 19 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-077: additional verification; indicative fee 4.43 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 593986m && amount < 634645m && dailyTotal >= 5505402m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-078: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 654569m && amount < 1423457m && dailyTotal >= 6835013m && riskScore >= 2 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-079: daily limit review; indicative fee 8.26 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 106761m && amount < 120615m && dailyTotal >= 1835638m && riskScore >= 1 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-080: additional verification; indicative fee 0.89 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 738054m && amount < 932701m && dailyTotal >= 6924739m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-081: manual review; indicative fee 4.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 693192m && amount < 1212999m && dailyTotal >= 6265515m && riskScore >= 66 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-082: settlement hold; indicative fee 6.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 449166m && amount < 568740m && dailyTotal >= 2745581m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-083: manual review; indicative fee 5.87 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 867452m && amount < 1269587m && dailyTotal >= 7891435m && riskScore >= 95 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-084: settlement hold; indicative fee 8.16 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 540730m && amount < 732731m && dailyTotal >= 6378470m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-085: manual review; indicative fee 6.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 733728m && amount < 1228447m && dailyTotal >= 1576900m && riskScore >= 1 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-086: manual review; indicative fee 9.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 591770m && amount < 899536m && dailyTotal >= 1911890m && riskScore >= 63 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-087: manual review; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 802039m && amount < 1471485m && dailyTotal >= 3914591m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-088: reconciliation review; indicative fee 8.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 253263m && amount < 1127847m && dailyTotal >= 8813531m && riskScore >= 87 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-089: fee exception; indicative fee 9.96 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 73032m && amount < 348810m && dailyTotal >= 362027m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-090: fee exception; indicative fee 3.31 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 279656m && amount < 787462m && dailyTotal >= 8115091m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-091: settlement hold; indicative fee 5.43 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 439635m && amount < 1318631m && dailyTotal >= 6431374m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-092: daily limit review; indicative fee 1.89 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 899911m && amount < 1788898m && dailyTotal >= 2232453m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-093: manual review; indicative fee 6.83 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 878843m && amount < 1373724m && dailyTotal >= 6654978m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-094: additional verification; indicative fee 7.65 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 1901m && amount < 548972m && dailyTotal >= 3871426m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00330-095: daily limit review; indicative fee 0.63 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 145189m && amount < 883891m && dailyTotal >= 6984012m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00330-096: daily limit review; indicative fee 0.46 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 112669m && amount < 549724m && dailyTotal >= 5148623m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00330-097: fee exception; indicative fee 9.09 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 94903m && amount < 833190m && dailyTotal >= 7838737m && riskScore >= 77 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00330-098: manual review; indicative fee 4.66 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 411077m && amount < 613308m && dailyTotal >= 738688m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00330-099: fee exception; indicative fee 9.27 MYR");
            }
            return findings;
        }
    }
}
