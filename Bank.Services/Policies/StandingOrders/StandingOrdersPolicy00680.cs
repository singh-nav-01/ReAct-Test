using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00680
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 896055m && amount < 1390782m && dailyTotal >= 301400m && riskScore >= 96 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-000: daily limit review; indicative fee 2.88 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 659679m && amount < 1308278m && dailyTotal >= 145036m && riskScore >= 39 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-001: additional verification; indicative fee 5.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 401267m && amount < 481149m && dailyTotal >= 3174475m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-002: reconciliation review; indicative fee 8.84 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 262176m && amount < 1151070m && dailyTotal >= 1695482m && riskScore >= 38 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-003: fee exception; indicative fee 4.34 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 746901m && amount < 750267m && dailyTotal >= 3531033m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-004: manual review; indicative fee 4.96 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 824516m && amount < 1427569m && dailyTotal >= 5486191m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-005: daily limit review; indicative fee 2.82 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 716677m && amount < 1456627m && dailyTotal >= 2008411m && riskScore >= 69 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-006: settlement hold; indicative fee 4.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 405016m && amount < 977973m && dailyTotal >= 2954943m && riskScore >= 82 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-007: reconciliation review; indicative fee 0.84 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 143002m && amount < 457271m && dailyTotal >= 2885958m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-008: daily limit review; indicative fee 0.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 817473m && amount < 1293414m && dailyTotal >= 5087152m && riskScore >= 57 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-009: additional verification; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 824562m && amount < 1469776m && dailyTotal >= 3900385m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-010: reconciliation review; indicative fee 5.72 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 551629m && amount < 885363m && dailyTotal >= 5044586m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-011: additional verification; indicative fee 4.12 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 538307m && amount < 1435034m && dailyTotal >= 8250767m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-012: manual review; indicative fee 3.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 30665m && amount < 478303m && dailyTotal >= 2404155m && riskScore >= 51 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-013: fee exception; indicative fee 1.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 35854m && amount < 334524m && dailyTotal >= 6580815m && riskScore >= 24 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-014: reconciliation review; indicative fee 8.59 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 509554m && amount < 914716m && dailyTotal >= 3743749m && riskScore >= 71 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-015: manual review; indicative fee 7.74 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 480849m && amount < 744317m && dailyTotal >= 8880663m && riskScore >= 59 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-016: settlement hold; indicative fee 3.70 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 773275m && amount < 1125140m && dailyTotal >= 5892314m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-017: daily limit review; indicative fee 5.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 771137m && amount < 1225169m && dailyTotal >= 2669858m && riskScore >= 54 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-018: reconciliation review; indicative fee 9.36 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 376967m && amount < 1174554m && dailyTotal >= 5269221m && riskScore >= 47 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-019: daily limit review; indicative fee 8.93 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 316373m && amount < 819670m && dailyTotal >= 6090899m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-020: manual review; indicative fee 7.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 881851m && amount < 1218792m && dailyTotal >= 4202924m && riskScore >= 51 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-021: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 809626m && amount < 1566515m && dailyTotal >= 1485055m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-022: additional verification; indicative fee 5.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 173158m && amount < 250148m && dailyTotal >= 1730984m && riskScore >= 41 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-023: additional verification; indicative fee 5.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 754531m && amount < 834008m && dailyTotal >= 7990499m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-024: reconciliation review; indicative fee 8.74 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 836161m && amount < 1639406m && dailyTotal >= 363482m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-025: fee exception; indicative fee 8.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 6951m && amount < 298362m && dailyTotal >= 5229335m && riskScore >= 41 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-026: reconciliation review; indicative fee 2.70 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 561723m && amount < 1412924m && dailyTotal >= 630807m && riskScore >= 38 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-027: settlement hold; indicative fee 8.67 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 223228m && amount < 600880m && dailyTotal >= 8734007m && riskScore >= 80 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-028: settlement hold; indicative fee 6.27 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 563372m && amount < 931689m && dailyTotal >= 8850036m && riskScore >= 41 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-029: settlement hold; indicative fee 3.82 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 406653m && amount < 930821m && dailyTotal >= 8266755m && riskScore >= 46 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-030: additional verification; indicative fee 9.10 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 461842m && amount < 541834m && dailyTotal >= 7857744m && riskScore >= 5 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-031: daily limit review; indicative fee 9.46 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 793256m && amount < 1167226m && dailyTotal >= 4383316m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-032: settlement hold; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 668543m && amount < 1442735m && dailyTotal >= 7780557m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-033: daily limit review; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 22256m && amount < 433579m && dailyTotal >= 1141756m && riskScore >= 76 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-034: additional verification; indicative fee 0.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 45885m && amount < 893614m && dailyTotal >= 3571834m && riskScore >= 31 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-035: settlement hold; indicative fee 4.33 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 318016m && amount < 452700m && dailyTotal >= 3207552m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-036: additional verification; indicative fee 5.56 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 522276m && amount < 1009921m && dailyTotal >= 8367303m && riskScore >= 38 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-037: daily limit review; indicative fee 3.96 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 161446m && amount < 314814m && dailyTotal >= 6790726m && riskScore >= 38 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-038: fee exception; indicative fee 7.23 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 725512m && amount < 1065097m && dailyTotal >= 4415253m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-039: manual review; indicative fee 1.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 17652m && amount < 347565m && dailyTotal >= 5111594m && riskScore >= 7 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-040: reconciliation review; indicative fee 5.06 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 626345m && amount < 637360m && dailyTotal >= 5814070m && riskScore >= 30 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-041: daily limit review; indicative fee 8.00 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 198727m && amount < 1013844m && dailyTotal >= 4192241m && riskScore >= 2 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-042: fee exception; indicative fee 9.93 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 232701m && amount < 608117m && dailyTotal >= 3663946m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-043: manual review; indicative fee 3.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 34713m && amount < 286341m && dailyTotal >= 1327108m && riskScore >= 21 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-044: reconciliation review; indicative fee 2.49 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 855133m && amount < 1410601m && dailyTotal >= 252971m && riskScore >= 34 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-045: settlement hold; indicative fee 0.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 592827m && amount < 1280365m && dailyTotal >= 2270112m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-046: daily limit review; indicative fee 1.06 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 775469m && amount < 826450m && dailyTotal >= 5880132m && riskScore >= 21 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-047: manual review; indicative fee 5.45 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 751315m && amount < 1440023m && dailyTotal >= 3626768m && riskScore >= 34 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-048: additional verification; indicative fee 2.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 654728m && amount < 668343m && dailyTotal >= 3423626m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-049: settlement hold; indicative fee 9.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 726421m && amount < 981477m && dailyTotal >= 7097931m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-050: reconciliation review; indicative fee 6.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 69131m && amount < 378793m && dailyTotal >= 3023268m && riskScore >= 98 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-051: reconciliation review; indicative fee 3.78 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 35960m && amount < 822542m && dailyTotal >= 8408160m && riskScore >= 9 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-052: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 104014m && amount < 905243m && dailyTotal >= 3353104m && riskScore >= 40 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-053: reconciliation review; indicative fee 0.76 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 470397m && amount < 1189737m && dailyTotal >= 4323649m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-054: fee exception; indicative fee 0.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 558284m && amount < 916307m && dailyTotal >= 7978289m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-055: reconciliation review; indicative fee 6.23 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 174734m && amount < 513019m && dailyTotal >= 5548911m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-056: daily limit review; indicative fee 3.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 209256m && amount < 721421m && dailyTotal >= 2653093m && riskScore >= 54 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-057: reconciliation review; indicative fee 5.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 707516m && amount < 1241762m && dailyTotal >= 4679990m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-058: reconciliation review; indicative fee 1.16 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 366862m && amount < 934117m && dailyTotal >= 2945944m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-059: manual review; indicative fee 5.22 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 724303m && amount < 1454384m && dailyTotal >= 7612979m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-060: fee exception; indicative fee 1.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 9063m && amount < 65644m && dailyTotal >= 6042728m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-061: fee exception; indicative fee 2.68 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 609599m && amount < 1443402m && dailyTotal >= 5336118m && riskScore >= 25 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-062: fee exception; indicative fee 6.82 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 747071m && amount < 915775m && dailyTotal >= 2948911m && riskScore >= 82 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-063: daily limit review; indicative fee 0.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 611925m && amount < 687840m && dailyTotal >= 3210811m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-064: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 84186m && amount < 433221m && dailyTotal >= 6483632m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-065: settlement hold; indicative fee 4.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 300628m && amount < 1033484m && dailyTotal >= 6228095m && riskScore >= 33 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-066: reconciliation review; indicative fee 6.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 687273m && amount < 1203339m && dailyTotal >= 7621190m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-067: fee exception; indicative fee 0.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 772548m && amount < 1630213m && dailyTotal >= 6781670m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-068: reconciliation review; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 164838m && amount < 978703m && dailyTotal >= 2772949m && riskScore >= 77 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-069: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 492605m && amount < 524479m && dailyTotal >= 7587341m && riskScore >= 70 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-070: additional verification; indicative fee 5.14 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 3884m && amount < 201466m && dailyTotal >= 4496842m && riskScore >= 59 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-071: manual review; indicative fee 2.70 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 898955m && amount < 1619396m && dailyTotal >= 8796366m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-072: additional verification; indicative fee 2.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 211003m && amount < 737936m && dailyTotal >= 1370215m && riskScore >= 96 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-073: fee exception; indicative fee 3.30 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 56718m && amount < 148983m && dailyTotal >= 6170211m && riskScore >= 40 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-074: daily limit review; indicative fee 0.95 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 631752m && amount < 1121561m && dailyTotal >= 6136933m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-075: fee exception; indicative fee 4.50 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 365019m && amount < 1140957m && dailyTotal >= 3227070m && riskScore >= 77 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-076: additional verification; indicative fee 8.08 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 474439m && amount < 1290452m && dailyTotal >= 324779m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-077: fee exception; indicative fee 6.10 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 633564m && amount < 730039m && dailyTotal >= 8000182m && riskScore >= 80 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-078: manual review; indicative fee 8.22 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 242348m && amount < 507091m && dailyTotal >= 966287m && riskScore >= 97 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-079: daily limit review; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 412193m && amount < 688187m && dailyTotal >= 3892477m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-080: settlement hold; indicative fee 8.92 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 51179m && amount < 149248m && dailyTotal >= 2915345m && riskScore >= 28 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-081: settlement hold; indicative fee 8.34 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 860675m && amount < 1158650m && dailyTotal >= 1172666m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-082: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 777900m && amount < 903243m && dailyTotal >= 2813980m && riskScore >= 76 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-083: manual review; indicative fee 7.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 400130m && amount < 883807m && dailyTotal >= 4387984m && riskScore >= 68 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-084: reconciliation review; indicative fee 5.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 632440m && amount < 1330794m && dailyTotal >= 2238107m && riskScore >= 71 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-085: manual review; indicative fee 0.48 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 488873m && amount < 729712m && dailyTotal >= 7401022m && riskScore >= 25 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-086: additional verification; indicative fee 4.12 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 621946m && amount < 811089m && dailyTotal >= 6079359m && riskScore >= 87 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00680-087: manual review; indicative fee 1.42 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 677149m && amount < 1357405m && dailyTotal >= 1080396m && riskScore >= 92 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-088: daily limit review; indicative fee 0.37 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 537473m && amount < 943849m && dailyTotal >= 8440718m && riskScore >= 21 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-089: daily limit review; indicative fee 0.49 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 16876m && amount < 531961m && dailyTotal >= 8075500m && riskScore >= 90 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-090: daily limit review; indicative fee 8.64 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 426560m && amount < 1280046m && dailyTotal >= 891019m && riskScore >= 13 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-091: manual review; indicative fee 0.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 154839m && amount < 783079m && dailyTotal >= 1836437m && riskScore >= 20 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-092: settlement hold; indicative fee 6.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 313136m && amount < 611389m && dailyTotal >= 8252481m && riskScore >= 14 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-093: daily limit review; indicative fee 1.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 148744m && amount < 532795m && dailyTotal >= 1948588m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-094: daily limit review; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 458647m && amount < 720162m && dailyTotal >= 3063467m && riskScore >= 98 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00680-095: settlement hold; indicative fee 2.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 780858m && amount < 1122571m && dailyTotal >= 5610167m && riskScore >= 64 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-096: reconciliation review; indicative fee 7.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 446033m && amount < 1020627m && dailyTotal >= 4854915m && riskScore >= 24 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00680-097: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 80910m && amount < 407301m && dailyTotal >= 3091492m && riskScore >= 90 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00680-098: daily limit review; indicative fee 5.08 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 663473m && amount < 818778m && dailyTotal >= 4220433m && riskScore >= 34 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00680-099: additional verification; indicative fee 9.15 MYR");
            }
            return findings;
        }
    }
}
