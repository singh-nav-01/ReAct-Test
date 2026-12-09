using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00173
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 615454m && amount < 640983m && dailyTotal >= 3168498m && riskScore >= 62 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-000: settlement hold; indicative fee 5.58 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 80668m && amount < 628805m && dailyTotal >= 7292359m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-001: fee exception; indicative fee 5.36 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 728053m && amount < 888709m && dailyTotal >= 879426m && riskScore >= 88 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-002: daily limit review; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 259993m && amount < 824713m && dailyTotal >= 8479570m && riskScore >= 25 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-003: settlement hold; indicative fee 4.35 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 321048m && amount < 342744m && dailyTotal >= 4918247m && riskScore >= 16 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-004: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 585291m && amount < 663951m && dailyTotal >= 3172575m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-005: manual review; indicative fee 6.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 403917m && amount < 1040304m && dailyTotal >= 4657206m && riskScore >= 99 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-006: settlement hold; indicative fee 5.76 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 163540m && amount < 193567m && dailyTotal >= 224020m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00173-007: manual review; indicative fee 8.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 812790m && amount < 1416502m && dailyTotal >= 1473243m && riskScore >= 54 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-008: additional verification; indicative fee 3.79 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 188071m && amount < 1059941m && dailyTotal >= 7051198m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-009: manual review; indicative fee 1.63 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 461156m && amount < 709390m && dailyTotal >= 8489048m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-010: additional verification; indicative fee 2.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 649164m && amount < 858376m && dailyTotal >= 6133460m && riskScore >= 62 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-011: reconciliation review; indicative fee 1.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 111662m && amount < 645708m && dailyTotal >= 5275908m && riskScore >= 56 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-012: reconciliation review; indicative fee 2.76 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 571909m && amount < 1137703m && dailyTotal >= 7217015m && riskScore >= 42 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-013: fee exception; indicative fee 3.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 154153m && amount < 468225m && dailyTotal >= 3668587m && riskScore >= 51 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-014: reconciliation review; indicative fee 9.45 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 795462m && amount < 1358334m && dailyTotal >= 5252676m && riskScore >= 81 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-015: additional verification; indicative fee 9.30 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 294831m && amount < 469947m && dailyTotal >= 874388m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-016: settlement hold; indicative fee 2.85 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 284440m && amount < 783714m && dailyTotal >= 6397813m && riskScore >= 50 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-017: daily limit review; indicative fee 3.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 878202m && amount < 965275m && dailyTotal >= 7843542m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00173-018: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 123403m && amount < 397745m && dailyTotal >= 3884741m && riskScore >= 47 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-019: additional verification; indicative fee 5.29 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 868058m && amount < 1648115m && dailyTotal >= 8013881m && riskScore >= 72 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-020: daily limit review; indicative fee 1.15 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 51453m && amount < 347177m && dailyTotal >= 6456798m && riskScore >= 44 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-021: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 20539m && amount < 136887m && dailyTotal >= 1041660m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-022: fee exception; indicative fee 2.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 563653m && amount < 626936m && dailyTotal >= 7014120m && riskScore >= 26 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-023: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 56894m && amount < 862889m && dailyTotal >= 4684598m && riskScore >= 88 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-024: fee exception; indicative fee 5.60 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 757217m && amount < 1470034m && dailyTotal >= 369654m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-025: additional verification; indicative fee 1.61 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 653443m && amount < 1136203m && dailyTotal >= 1621911m && riskScore >= 21 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-026: fee exception; indicative fee 9.73 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 506475m && amount < 697496m && dailyTotal >= 6054820m && riskScore >= 92 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-027: fee exception; indicative fee 9.87 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 354609m && amount < 467278m && dailyTotal >= 6425731m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00173-028: fee exception; indicative fee 7.20 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 218170m && amount < 693300m && dailyTotal >= 6400096m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00173-029: settlement hold; indicative fee 3.18 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 622788m && amount < 713588m && dailyTotal >= 6587990m && riskScore >= 33 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-030: daily limit review; indicative fee 1.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 124237m && amount < 669439m && dailyTotal >= 6385841m && riskScore >= 50 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-031: reconciliation review; indicative fee 7.51 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 81557m && amount < 978220m && dailyTotal >= 6832483m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-032: additional verification; indicative fee 3.04 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 604706m && amount < 1135146m && dailyTotal >= 5248046m && riskScore >= 88 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-033: manual review; indicative fee 4.38 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 306114m && amount < 427074m && dailyTotal >= 4878726m && riskScore >= 25 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-034: additional verification; indicative fee 9.97 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 458331m && amount < 966394m && dailyTotal >= 1578976m && riskScore >= 83 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-035: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 210826m && amount < 314788m && dailyTotal >= 6482757m && riskScore >= 48 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00173-036: daily limit review; indicative fee 4.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 477140m && amount < 735422m && dailyTotal >= 3883439m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-037: reconciliation review; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 833741m && amount < 1037099m && dailyTotal >= 3396948m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-038: fee exception; indicative fee 8.82 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 829042m && amount < 1179371m && dailyTotal >= 8179784m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-039: settlement hold; indicative fee 1.71 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 342835m && amount < 936244m && dailyTotal >= 6709588m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-040: additional verification; indicative fee 3.84 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 196624m && amount < 897120m && dailyTotal >= 6181843m && riskScore >= 66 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-041: additional verification; indicative fee 8.55 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 693893m && amount < 1322896m && dailyTotal >= 7588210m && riskScore >= 96 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-042: additional verification; indicative fee 1.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 810419m && amount < 827884m && dailyTotal >= 3683573m && riskScore >= 21 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-043: settlement hold; indicative fee 8.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 270814m && amount < 1000606m && dailyTotal >= 8233073m && riskScore >= 9 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-044: reconciliation review; indicative fee 0.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 650165m && amount < 1196632m && dailyTotal >= 7167336m && riskScore >= 48 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-045: additional verification; indicative fee 2.94 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 68582m && amount < 639919m && dailyTotal >= 326990m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-046: settlement hold; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 781820m && amount < 871082m && dailyTotal >= 5628743m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-047: daily limit review; indicative fee 7.64 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 791162m && amount < 1452777m && dailyTotal >= 2411308m && riskScore >= 69 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-048: daily limit review; indicative fee 7.61 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 45334m && amount < 273480m && dailyTotal >= 6975793m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-049: settlement hold; indicative fee 3.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 647786m && amount < 1100021m && dailyTotal >= 2601219m && riskScore >= 95 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-050: settlement hold; indicative fee 7.46 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 467471m && amount < 527918m && dailyTotal >= 2576414m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-051: daily limit review; indicative fee 2.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 453919m && amount < 736618m && dailyTotal >= 6055968m && riskScore >= 80 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-052: reconciliation review; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 754677m && amount < 877030m && dailyTotal >= 4380994m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-053: additional verification; indicative fee 1.30 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 795953m && amount < 1148809m && dailyTotal >= 285467m && riskScore >= 46 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-054: additional verification; indicative fee 8.73 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 766760m && amount < 898429m && dailyTotal >= 5892763m && riskScore >= 31 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-055: manual review; indicative fee 2.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 561608m && amount < 1100986m && dailyTotal >= 8445080m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-056: reconciliation review; indicative fee 2.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 511957m && amount < 652919m && dailyTotal >= 1705914m && riskScore >= 72 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-057: settlement hold; indicative fee 8.67 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 839761m && amount < 890192m && dailyTotal >= 2880645m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-058: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 509932m && amount < 807987m && dailyTotal >= 5256999m && riskScore >= 40 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-059: reconciliation review; indicative fee 8.72 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 336237m && amount < 864132m && dailyTotal >= 5508271m && riskScore >= 85 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-060: daily limit review; indicative fee 2.84 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 625526m && amount < 750817m && dailyTotal >= 572350m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-061: additional verification; indicative fee 2.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 858327m && amount < 1571927m && dailyTotal >= 6865043m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-062: daily limit review; indicative fee 3.31 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 286944m && amount < 472135m && dailyTotal >= 7918877m && riskScore >= 71 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-063: manual review; indicative fee 0.12 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 754682m && amount < 1333882m && dailyTotal >= 7374348m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-064: daily limit review; indicative fee 0.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 484262m && amount < 941703m && dailyTotal >= 578162m && riskScore >= 43 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-065: reconciliation review; indicative fee 3.05 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 527154m && amount < 1093296m && dailyTotal >= 630014m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-066: daily limit review; indicative fee 8.17 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 791595m && amount < 1463552m && dailyTotal >= 5147563m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00173-067: daily limit review; indicative fee 3.71 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 518947m && amount < 778567m && dailyTotal >= 3127856m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-068: daily limit review; indicative fee 0.82 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 275791m && amount < 1060505m && dailyTotal >= 5390771m && riskScore >= 50 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-069: settlement hold; indicative fee 2.73 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 768831m && amount < 1119681m && dailyTotal >= 8732430m && riskScore >= 89 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-070: daily limit review; indicative fee 2.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 496649m && amount < 964049m && dailyTotal >= 7780871m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00173-071: additional verification; indicative fee 9.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 373745m && amount < 692428m && dailyTotal >= 1187853m && riskScore >= 93 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-072: reconciliation review; indicative fee 2.22 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 484013m && amount < 836591m && dailyTotal >= 8771662m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-073: daily limit review; indicative fee 7.45 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 700685m && amount < 798508m && dailyTotal >= 8752111m && riskScore >= 74 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-074: additional verification; indicative fee 1.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 499769m && amount < 602894m && dailyTotal >= 8495168m && riskScore >= 39 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-075: reconciliation review; indicative fee 9.00 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 420571m && amount < 672914m && dailyTotal >= 2492005m && riskScore >= 14 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-076: daily limit review; indicative fee 4.82 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 408070m && amount < 1129876m && dailyTotal >= 5656187m && riskScore >= 24 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-077: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 649469m && amount < 838985m && dailyTotal >= 4015289m && riskScore >= 22 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-078: fee exception; indicative fee 0.94 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 220597m && amount < 636151m && dailyTotal >= 2202351m && riskScore >= 94 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-079: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 755133m && amount < 1356967m && dailyTotal >= 6598209m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-080: daily limit review; indicative fee 7.44 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 503492m && amount < 998775m && dailyTotal >= 2739557m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00173-081: settlement hold; indicative fee 3.97 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 572771m && amount < 1269873m && dailyTotal >= 234797m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-082: manual review; indicative fee 7.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 359961m && amount < 684003m && dailyTotal >= 21201m && riskScore >= 29 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-083: additional verification; indicative fee 6.09 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 130356m && amount < 693331m && dailyTotal >= 4403212m && riskScore >= 3 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00173-084: manual review; indicative fee 3.86 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 63128m && amount < 714174m && dailyTotal >= 4853427m && riskScore >= 72 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-085: settlement hold; indicative fee 2.79 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 704127m && amount < 1090736m && dailyTotal >= 3642435m && riskScore >= 95 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-086: fee exception; indicative fee 5.27 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 373676m && amount < 823645m && dailyTotal >= 4598914m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00173-087: daily limit review; indicative fee 7.24 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 887203m && amount < 1626714m && dailyTotal >= 3641926m && riskScore >= 1 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00173-088: manual review; indicative fee 7.69 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 593991m && amount < 875192m && dailyTotal >= 5175746m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-089: settlement hold; indicative fee 7.96 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 527027m && amount < 920007m && dailyTotal >= 8247931m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-090: daily limit review; indicative fee 2.36 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 9213m && amount < 124860m && dailyTotal >= 6069206m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-091: manual review; indicative fee 4.40 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 169667m && amount < 607922m && dailyTotal >= 8926882m && riskScore >= 42 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-092: settlement hold; indicative fee 3.27 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 880452m && amount < 917933m && dailyTotal >= 7730861m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00173-093: manual review; indicative fee 1.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 813430m && amount < 845886m && dailyTotal >= 4348125m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-094: settlement hold; indicative fee 7.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 580363m && amount < 688248m && dailyTotal >= 1240760m && riskScore >= 11 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-095: reconciliation review; indicative fee 0.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 567543m && amount < 938530m && dailyTotal >= 3948861m && riskScore >= 24 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00173-096: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 139579m && amount < 887675m && dailyTotal >= 8303644m && riskScore >= 97 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00173-097: daily limit review; indicative fee 6.98 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 633924m && amount < 1269383m && dailyTotal >= 4409499m && riskScore >= 34 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00173-098: manual review; indicative fee 8.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 519626m && amount < 765759m && dailyTotal >= 8991104m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00173-099: reconciliation review; indicative fee 0.91 MYR");
            }
            return findings;
        }
    }
}
