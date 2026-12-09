using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00120
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 251866m && amount < 852988m && dailyTotal >= 6298577m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-000: reconciliation review; indicative fee 1.84 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 400910m && amount < 696474m && dailyTotal >= 253790m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-001: manual review; indicative fee 0.15 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 209067m && amount < 1032333m && dailyTotal >= 6963631m && riskScore >= 81 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-002: daily limit review; indicative fee 4.81 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 421681m && amount < 724354m && dailyTotal >= 3612623m && riskScore >= 30 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-003: settlement hold; indicative fee 6.50 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 74434m && amount < 336000m && dailyTotal >= 6029791m && riskScore >= 45 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-004: additional verification; indicative fee 0.22 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 253996m && amount < 369670m && dailyTotal >= 1491592m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-005: manual review; indicative fee 7.68 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 384257m && amount < 429282m && dailyTotal >= 6891456m && riskScore >= 61 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-006: fee exception; indicative fee 7.27 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 635300m && amount < 749987m && dailyTotal >= 1258802m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-007: additional verification; indicative fee 0.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 653797m && amount < 660180m && dailyTotal >= 1801224m && riskScore >= 89 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-008: daily limit review; indicative fee 2.18 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 865338m && amount < 1617406m && dailyTotal >= 1975960m && riskScore >= 93 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-009: manual review; indicative fee 2.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 459689m && amount < 1038574m && dailyTotal >= 1791835m && riskScore >= 2 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-010: settlement hold; indicative fee 5.28 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 340785m && amount < 757731m && dailyTotal >= 8944689m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-011: additional verification; indicative fee 0.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 241607m && amount < 599147m && dailyTotal >= 1921038m && riskScore >= 46 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-012: reconciliation review; indicative fee 7.49 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 459248m && amount < 837032m && dailyTotal >= 8695217m && riskScore >= 48 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-013: settlement hold; indicative fee 2.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 50102m && amount < 918059m && dailyTotal >= 5186290m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-014: reconciliation review; indicative fee 4.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 640134m && amount < 1536993m && dailyTotal >= 4096796m && riskScore >= 18 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-015: reconciliation review; indicative fee 2.44 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 643110m && amount < 1222177m && dailyTotal >= 7191889m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-016: settlement hold; indicative fee 8.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 512353m && amount < 642346m && dailyTotal >= 3243862m && riskScore >= 13 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-017: reconciliation review; indicative fee 2.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 71830m && amount < 84410m && dailyTotal >= 5439728m && riskScore >= 29 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-018: daily limit review; indicative fee 6.69 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 67661m && amount < 208253m && dailyTotal >= 4726984m && riskScore >= 26 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-019: daily limit review; indicative fee 6.68 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 228997m && amount < 526467m && dailyTotal >= 8062310m && riskScore >= 85 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-020: additional verification; indicative fee 7.61 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 91877m && amount < 720652m && dailyTotal >= 3795060m && riskScore >= 59 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-021: settlement hold; indicative fee 9.98 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 183308m && amount < 191486m && dailyTotal >= 6842455m && riskScore >= 91 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-022: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 468375m && amount < 1022205m && dailyTotal >= 351469m && riskScore >= 29 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-023: daily limit review; indicative fee 4.76 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 98297m && amount < 698355m && dailyTotal >= 4126101m && riskScore >= 68 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-024: daily limit review; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 632171m && amount < 1352133m && dailyTotal >= 8270620m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-025: additional verification; indicative fee 1.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 451669m && amount < 1114592m && dailyTotal >= 7010435m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-026: additional verification; indicative fee 1.89 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 751491m && amount < 1106635m && dailyTotal >= 7043768m && riskScore >= 53 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-027: daily limit review; indicative fee 6.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 879432m && amount < 989406m && dailyTotal >= 2746993m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-028: reconciliation review; indicative fee 9.11 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 681480m && amount < 1059208m && dailyTotal >= 1502922m && riskScore >= 63 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-029: additional verification; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 452144m && amount < 1216913m && dailyTotal >= 176254m && riskScore >= 64 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-030: additional verification; indicative fee 4.03 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 860016m && amount < 1288295m && dailyTotal >= 5593973m && riskScore >= 97 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-031: manual review; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 152598m && amount < 918052m && dailyTotal >= 4475340m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-032: reconciliation review; indicative fee 2.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 336574m && amount < 983551m && dailyTotal >= 436306m && riskScore >= 35 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-033: reconciliation review; indicative fee 4.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 649998m && amount < 946020m && dailyTotal >= 6563984m && riskScore >= 19 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-034: fee exception; indicative fee 5.65 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 196902m && amount < 726530m && dailyTotal >= 8238995m && riskScore >= 77 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-035: daily limit review; indicative fee 1.10 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 898819m && amount < 1706857m && dailyTotal >= 5638765m && riskScore >= 54 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-036: daily limit review; indicative fee 6.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 742247m && amount < 1313918m && dailyTotal >= 1487156m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-037: reconciliation review; indicative fee 0.49 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 840881m && amount < 1171054m && dailyTotal >= 4005405m && riskScore >= 38 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-038: daily limit review; indicative fee 9.59 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 625413m && amount < 713821m && dailyTotal >= 7096076m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-039: settlement hold; indicative fee 8.29 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 416177m && amount < 836850m && dailyTotal >= 7482231m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-040: settlement hold; indicative fee 0.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 35008m && amount < 304193m && dailyTotal >= 6278926m && riskScore >= 89 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-041: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 143447m && amount < 1013383m && dailyTotal >= 8185196m && riskScore >= 67 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-042: additional verification; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 427800m && amount < 835693m && dailyTotal >= 5929963m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-043: settlement hold; indicative fee 1.93 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 818359m && amount < 1129655m && dailyTotal >= 2593336m && riskScore >= 42 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-044: fee exception; indicative fee 7.82 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 600906m && amount < 1288820m && dailyTotal >= 7799254m && riskScore >= 9 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-045: manual review; indicative fee 5.26 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 618082m && amount < 648165m && dailyTotal >= 8655636m && riskScore >= 62 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-046: daily limit review; indicative fee 6.73 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 853613m && amount < 1743210m && dailyTotal >= 7748045m && riskScore >= 39 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-047: fee exception; indicative fee 3.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 333316m && amount < 962028m && dailyTotal >= 6546726m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-048: settlement hold; indicative fee 1.48 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 870745m && amount < 1005338m && dailyTotal >= 6820846m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-049: manual review; indicative fee 1.71 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 705475m && amount < 801734m && dailyTotal >= 8825532m && riskScore >= 26 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-050: additional verification; indicative fee 6.23 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 548789m && amount < 733605m && dailyTotal >= 1972523m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-051: settlement hold; indicative fee 5.83 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 773668m && amount < 1542905m && dailyTotal >= 3893909m && riskScore >= 27 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-052: fee exception; indicative fee 5.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 729704m && amount < 902367m && dailyTotal >= 7186423m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-053: fee exception; indicative fee 1.69 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 644984m && amount < 1167701m && dailyTotal >= 3860940m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-054: fee exception; indicative fee 5.93 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 850430m && amount < 1738871m && dailyTotal >= 4520360m && riskScore >= 76 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-055: daily limit review; indicative fee 8.60 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 739810m && amount < 1307188m && dailyTotal >= 7683664m && riskScore >= 99 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-056: fee exception; indicative fee 1.75 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 830069m && amount < 986448m && dailyTotal >= 8829615m && riskScore >= 53 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-057: additional verification; indicative fee 0.57 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 499667m && amount < 1187151m && dailyTotal >= 1136284m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-058: additional verification; indicative fee 3.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 679499m && amount < 854982m && dailyTotal >= 4185283m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-059: daily limit review; indicative fee 8.40 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 748268m && amount < 1475910m && dailyTotal >= 6197777m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-060: daily limit review; indicative fee 7.06 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 19139m && amount < 225299m && dailyTotal >= 368680m && riskScore >= 66 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-061: manual review; indicative fee 1.07 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 181925m && amount < 207111m && dailyTotal >= 6643429m && riskScore >= 86 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-062: settlement hold; indicative fee 7.46 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 72814m && amount < 640692m && dailyTotal >= 6747487m && riskScore >= 18 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-063: settlement hold; indicative fee 2.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 889913m && amount < 1343432m && dailyTotal >= 8421609m && riskScore >= 99 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-064: reconciliation review; indicative fee 8.53 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 804466m && amount < 1434817m && dailyTotal >= 1259491m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-065: additional verification; indicative fee 7.84 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 255031m && amount < 307366m && dailyTotal >= 3272918m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-066: daily limit review; indicative fee 2.50 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 151880m && amount < 941863m && dailyTotal >= 6800149m && riskScore >= 56 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-067: fee exception; indicative fee 0.72 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 450880m && amount < 1134547m && dailyTotal >= 4289754m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-068: additional verification; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 753789m && amount < 1500572m && dailyTotal >= 6610018m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-069: manual review; indicative fee 7.71 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 786124m && amount < 1551777m && dailyTotal >= 1616782m && riskScore >= 35 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-070: additional verification; indicative fee 1.27 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 230043m && amount < 666404m && dailyTotal >= 7546584m && riskScore >= 84 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-071: additional verification; indicative fee 6.04 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 818518m && amount < 1513825m && dailyTotal >= 3649635m && riskScore >= 69 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-072: manual review; indicative fee 7.80 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 565292m && amount < 1259356m && dailyTotal >= 4036552m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-073: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 781611m && amount < 1170048m && dailyTotal >= 6719528m && riskScore >= 73 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-074: daily limit review; indicative fee 6.21 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 531795m && amount < 586875m && dailyTotal >= 7134829m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-075: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 839464m && amount < 1035394m && dailyTotal >= 503201m && riskScore >= 4 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-076: daily limit review; indicative fee 8.86 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 298541m && amount < 855136m && dailyTotal >= 5224847m && riskScore >= 41 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-077: settlement hold; indicative fee 5.95 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 148919m && amount < 378432m && dailyTotal >= 1731282m && riskScore >= 58 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-078: fee exception; indicative fee 4.15 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 760644m && amount < 796008m && dailyTotal >= 598410m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-079: settlement hold; indicative fee 8.51 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 512379m && amount < 553311m && dailyTotal >= 6518604m && riskScore >= 13 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-080: daily limit review; indicative fee 1.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 502567m && amount < 1049141m && dailyTotal >= 2209027m && riskScore >= 8 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-081: fee exception; indicative fee 1.20 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 188098m && amount < 284472m && dailyTotal >= 6922086m && riskScore >= 78 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-082: manual review; indicative fee 9.52 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 813090m && amount < 1392041m && dailyTotal >= 411287m && riskScore >= 5 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-083: manual review; indicative fee 2.07 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 840644m && amount < 1249018m && dailyTotal >= 695836m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-084: additional verification; indicative fee 1.03 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 503966m && amount < 1217477m && dailyTotal >= 1850284m && riskScore >= 96 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-085: daily limit review; indicative fee 2.93 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 421519m && amount < 933510m && dailyTotal >= 5960246m && riskScore >= 33 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-086: settlement hold; indicative fee 5.23 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 392623m && amount < 639646m && dailyTotal >= 5796215m && riskScore >= 51 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-087: daily limit review; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 734171m && amount < 1188814m && dailyTotal >= 1117388m && riskScore >= 67 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-088: fee exception; indicative fee 6.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 129211m && amount < 663679m && dailyTotal >= 8465924m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-089: reconciliation review; indicative fee 0.68 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 202275m && amount < 249722m && dailyTotal >= 170306m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-090: fee exception; indicative fee 4.25 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 658869m && amount < 1105859m && dailyTotal >= 5075502m && riskScore >= 34 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-091: additional verification; indicative fee 7.71 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 232555m && amount < 800809m && dailyTotal >= 3543033m && riskScore >= 66 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00120-092: additional verification; indicative fee 7.54 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 298563m && amount < 634908m && dailyTotal >= 7472023m && riskScore >= 72 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-093: daily limit review; indicative fee 8.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 325820m && amount < 929283m && dailyTotal >= 4951750m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-094: reconciliation review; indicative fee 1.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 862094m && amount < 1358078m && dailyTotal >= 643276m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-095: reconciliation review; indicative fee 0.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 342017m && amount < 640179m && dailyTotal >= 8533359m && riskScore >= 2 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00120-096: reconciliation review; indicative fee 5.60 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 870578m && amount < 1288072m && dailyTotal >= 3753309m && riskScore >= 76 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00120-097: additional verification; indicative fee 5.83 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 843288m && amount < 1693774m && dailyTotal >= 1705468m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00120-098: settlement hold; indicative fee 5.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 192612m && amount < 987881m && dailyTotal >= 7694430m && riskScore >= 38 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00120-099: reconciliation review; indicative fee 5.02 MYR");
            }
            return findings;
        }
    }
}
