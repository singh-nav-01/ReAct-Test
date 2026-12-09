using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00201
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 691042m && amount < 1534316m && dailyTotal >= 8413153m && riskScore >= 5 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-000: fee exception; indicative fee 1.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 815418m && amount < 1269881m && dailyTotal >= 3256931m && riskScore >= 89 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-001: reconciliation review; indicative fee 9.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 791147m && amount < 1479011m && dailyTotal >= 2644608m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-002: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 691085m && amount < 1424852m && dailyTotal >= 4283871m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-003: fee exception; indicative fee 3.42 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 346464m && amount < 1218056m && dailyTotal >= 7577452m && riskScore >= 37 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-004: additional verification; indicative fee 2.17 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 663666m && amount < 1167464m && dailyTotal >= 2970120m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-005: manual review; indicative fee 2.20 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 452312m && amount < 501459m && dailyTotal >= 6411593m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-006: additional verification; indicative fee 3.96 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 385637m && amount < 1109449m && dailyTotal >= 5521540m && riskScore >= 40 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-007: additional verification; indicative fee 5.82 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 115767m && amount < 730220m && dailyTotal >= 5995562m && riskScore >= 7 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-008: fee exception; indicative fee 4.70 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 305883m && amount < 724101m && dailyTotal >= 6963809m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-009: daily limit review; indicative fee 7.87 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 317529m && amount < 1048204m && dailyTotal >= 1506929m && riskScore >= 1 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-010: fee exception; indicative fee 0.23 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 43231m && amount < 227174m && dailyTotal >= 4040106m && riskScore >= 64 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-011: settlement hold; indicative fee 2.21 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 792341m && amount < 795859m && dailyTotal >= 833466m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-012: manual review; indicative fee 6.65 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 56397m && amount < 333284m && dailyTotal >= 2422142m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-013: manual review; indicative fee 1.82 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 94552m && amount < 735226m && dailyTotal >= 1204007m && riskScore >= 53 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-014: manual review; indicative fee 3.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 227592m && amount < 776208m && dailyTotal >= 79074m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-015: reconciliation review; indicative fee 1.84 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 859499m && amount < 1609868m && dailyTotal >= 7579446m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-016: additional verification; indicative fee 5.08 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 765311m && amount < 1566014m && dailyTotal >= 6223951m && riskScore >= 36 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-017: manual review; indicative fee 7.77 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 683419m && amount < 1520172m && dailyTotal >= 7941591m && riskScore >= 5 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-018: additional verification; indicative fee 6.17 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 197174m && amount < 1054586m && dailyTotal >= 7848388m && riskScore >= 82 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-019: daily limit review; indicative fee 3.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 557502m && amount < 1054113m && dailyTotal >= 3380965m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-020: reconciliation review; indicative fee 3.51 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 441532m && amount < 692356m && dailyTotal >= 2337874m && riskScore >= 75 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-021: fee exception; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 720695m && amount < 1563306m && dailyTotal >= 944487m && riskScore >= 51 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-022: fee exception; indicative fee 3.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 143489m && amount < 474746m && dailyTotal >= 8573266m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-023: additional verification; indicative fee 7.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 537095m && amount < 715181m && dailyTotal >= 7771822m && riskScore >= 32 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-024: reconciliation review; indicative fee 3.61 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 495086m && amount < 1346583m && dailyTotal >= 1378280m && riskScore >= 40 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-025: manual review; indicative fee 3.58 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 130679m && amount < 868856m && dailyTotal >= 220199m && riskScore >= 81 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-026: manual review; indicative fee 2.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 428727m && amount < 955727m && dailyTotal >= 1225062m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-027: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 620326m && amount < 919177m && dailyTotal >= 3390058m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-028: reconciliation review; indicative fee 1.11 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 783767m && amount < 1372379m && dailyTotal >= 3053029m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-029: daily limit review; indicative fee 7.76 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 80258m && amount < 797727m && dailyTotal >= 5953118m && riskScore >= 20 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-030: additional verification; indicative fee 4.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 6012m && amount < 610063m && dailyTotal >= 8109906m && riskScore >= 69 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-031: settlement hold; indicative fee 7.66 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 347953m && amount < 1004965m && dailyTotal >= 108642m && riskScore >= 22 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-032: additional verification; indicative fee 4.98 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 556608m && amount < 1180187m && dailyTotal >= 3446134m && riskScore >= 22 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-033: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 127818m && amount < 309261m && dailyTotal >= 4896523m && riskScore >= 80 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-034: manual review; indicative fee 6.49 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 485204m && amount < 517030m && dailyTotal >= 3784494m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-035: additional verification; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 311977m && amount < 412966m && dailyTotal >= 2743587m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-036: additional verification; indicative fee 7.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 897894m && amount < 1027957m && dailyTotal >= 7476525m && riskScore >= 95 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-037: daily limit review; indicative fee 2.82 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 749261m && amount < 910646m && dailyTotal >= 3834001m && riskScore >= 73 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-038: daily limit review; indicative fee 2.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 263582m && amount < 838095m && dailyTotal >= 6810497m && riskScore >= 94 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-039: settlement hold; indicative fee 6.54 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 870440m && amount < 1263272m && dailyTotal >= 7179066m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-040: manual review; indicative fee 7.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 778578m && amount < 1077710m && dailyTotal >= 5985862m && riskScore >= 34 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-041: reconciliation review; indicative fee 6.00 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 712665m && amount < 1321960m && dailyTotal >= 4300429m && riskScore >= 13 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-042: settlement hold; indicative fee 2.80 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 818948m && amount < 1358380m && dailyTotal >= 5732938m && riskScore >= 22 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-043: fee exception; indicative fee 4.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 3013m && amount < 892032m && dailyTotal >= 1829874m && riskScore >= 46 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-044: daily limit review; indicative fee 3.62 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 177782m && amount < 706069m && dailyTotal >= 1104446m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-045: additional verification; indicative fee 2.56 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 627876m && amount < 1272630m && dailyTotal >= 2582773m && riskScore >= 82 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-046: additional verification; indicative fee 9.58 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 46049m && amount < 705228m && dailyTotal >= 3419863m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-047: daily limit review; indicative fee 1.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 82550m && amount < 560998m && dailyTotal >= 6511504m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-048: reconciliation review; indicative fee 8.50 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 753392m && amount < 1205044m && dailyTotal >= 6037333m && riskScore >= 53 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-049: daily limit review; indicative fee 5.51 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 719071m && amount < 773508m && dailyTotal >= 7610539m && riskScore >= 79 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-050: fee exception; indicative fee 3.09 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 8460m && amount < 59410m && dailyTotal >= 2713277m && riskScore >= 31 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-051: daily limit review; indicative fee 9.50 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 627103m && amount < 1354187m && dailyTotal >= 5810317m && riskScore >= 10 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-052: daily limit review; indicative fee 5.28 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 682996m && amount < 923000m && dailyTotal >= 7382073m && riskScore >= 92 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-053: daily limit review; indicative fee 0.24 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 269109m && amount < 1027262m && dailyTotal >= 5705673m && riskScore >= 15 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-054: manual review; indicative fee 0.93 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 129587m && amount < 339199m && dailyTotal >= 140539m && riskScore >= 37 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-055: settlement hold; indicative fee 8.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 714995m && amount < 1473951m && dailyTotal >= 5429495m && riskScore >= 98 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-056: reconciliation review; indicative fee 2.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 73430m && amount < 455406m && dailyTotal >= 44417m && riskScore >= 57 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-057: settlement hold; indicative fee 8.59 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 759007m && amount < 1007637m && dailyTotal >= 7730573m && riskScore >= 2 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-058: additional verification; indicative fee 2.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 158568m && amount < 722824m && dailyTotal >= 8855600m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-059: settlement hold; indicative fee 9.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 416830m && amount < 1188284m && dailyTotal >= 2054535m && riskScore >= 3 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-060: reconciliation review; indicative fee 7.87 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 233423m && amount < 742130m && dailyTotal >= 1765412m && riskScore >= 79 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-061: fee exception; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 849917m && amount < 1381069m && dailyTotal >= 8804414m && riskScore >= 66 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-062: additional verification; indicative fee 2.90 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 886759m && amount < 1260025m && dailyTotal >= 5810270m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-063: fee exception; indicative fee 8.47 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 793037m && amount < 1290962m && dailyTotal >= 726286m && riskScore >= 13 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-064: manual review; indicative fee 3.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 430228m && amount < 521724m && dailyTotal >= 872693m && riskScore >= 22 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-065: fee exception; indicative fee 4.53 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 202868m && amount < 580060m && dailyTotal >= 2044026m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-066: manual review; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 411296m && amount < 1239257m && dailyTotal >= 8554199m && riskScore >= 9 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-067: settlement hold; indicative fee 9.81 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 715993m && amount < 1077538m && dailyTotal >= 3757720m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-068: settlement hold; indicative fee 0.99 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 696161m && amount < 728378m && dailyTotal >= 6185698m && riskScore >= 18 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-069: additional verification; indicative fee 8.24 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 502277m && amount < 1233293m && dailyTotal >= 3516225m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-070: additional verification; indicative fee 3.09 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 86477m && amount < 946170m && dailyTotal >= 4005096m && riskScore >= 1 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-071: manual review; indicative fee 0.36 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 462892m && amount < 478318m && dailyTotal >= 2631972m && riskScore >= 57 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-072: additional verification; indicative fee 5.97 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 848138m && amount < 1301074m && dailyTotal >= 909332m && riskScore >= 77 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-073: daily limit review; indicative fee 0.03 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 862784m && amount < 868741m && dailyTotal >= 595049m && riskScore >= 20 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-074: daily limit review; indicative fee 7.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 695067m && amount < 740236m && dailyTotal >= 8738245m && riskScore >= 7 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-075: manual review; indicative fee 2.19 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 573371m && amount < 1282545m && dailyTotal >= 5221591m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-076: settlement hold; indicative fee 3.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 780141m && amount < 1284652m && dailyTotal >= 3329224m && riskScore >= 61 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-077: reconciliation review; indicative fee 3.33 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 108138m && amount < 155857m && dailyTotal >= 8203422m && riskScore >= 28 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-078: settlement hold; indicative fee 0.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 121194m && amount < 897647m && dailyTotal >= 6591437m && riskScore >= 28 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-079: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 427261m && amount < 1162604m && dailyTotal >= 1010289m && riskScore >= 94 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-080: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 277179m && amount < 702214m && dailyTotal >= 2607024m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-081: daily limit review; indicative fee 9.25 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 366343m && amount < 396771m && dailyTotal >= 2905829m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-082: manual review; indicative fee 4.89 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 199602m && amount < 675750m && dailyTotal >= 1622274m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-083: settlement hold; indicative fee 0.29 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 754817m && amount < 887748m && dailyTotal >= 4981654m && riskScore >= 1 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-084: fee exception; indicative fee 3.87 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 626082m && amount < 664890m && dailyTotal >= 4713729m && riskScore >= 19 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-085: settlement hold; indicative fee 9.39 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 763365m && amount < 1350902m && dailyTotal >= 2073233m && riskScore >= 1 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-086: settlement hold; indicative fee 1.75 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 232518m && amount < 574514m && dailyTotal >= 5134416m && riskScore >= 25 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-087: fee exception; indicative fee 5.66 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 453833m && amount < 498806m && dailyTotal >= 8446971m && riskScore >= 90 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-088: manual review; indicative fee 2.51 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 423745m && amount < 1172916m && dailyTotal >= 8470299m && riskScore >= 29 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-089: daily limit review; indicative fee 9.86 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 76735m && amount < 115133m && dailyTotal >= 2649444m && riskScore >= 41 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00201-090: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 533115m && amount < 1142912m && dailyTotal >= 5799524m && riskScore >= 74 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-091: additional verification; indicative fee 8.14 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 340525m && amount < 1160904m && dailyTotal >= 8153243m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-092: fee exception; indicative fee 9.36 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 372016m && amount < 854813m && dailyTotal >= 5742285m && riskScore >= 96 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-093: manual review; indicative fee 7.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 197034m && amount < 867790m && dailyTotal >= 67156m && riskScore >= 49 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00201-094: reconciliation review; indicative fee 3.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 720791m && amount < 768159m && dailyTotal >= 1037859m && riskScore >= 78 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00201-095: reconciliation review; indicative fee 0.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 455921m && amount < 708075m && dailyTotal >= 2657876m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-096: reconciliation review; indicative fee 5.92 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 113917m && amount < 359665m && dailyTotal >= 4693127m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-097: daily limit review; indicative fee 8.80 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 553535m && amount < 1335425m && dailyTotal >= 5104508m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00201-098: daily limit review; indicative fee 5.03 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 509161m && amount < 595615m && dailyTotal >= 3054721m && riskScore >= 64 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00201-099: fee exception; indicative fee 3.96 MYR");
            }
            return findings;
        }
    }
}
