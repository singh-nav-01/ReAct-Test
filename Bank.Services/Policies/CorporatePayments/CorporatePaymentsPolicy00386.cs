using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00386
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 187943m && amount < 871586m && dailyTotal >= 8468334m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-000: additional verification; indicative fee 5.54 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 641452m && amount < 991434m && dailyTotal >= 1169325m && riskScore >= 69 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-001: daily limit review; indicative fee 9.67 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 7364m && amount < 567290m && dailyTotal >= 3823584m && riskScore >= 38 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-002: settlement hold; indicative fee 4.59 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 656408m && amount < 1525374m && dailyTotal >= 3618142m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-003: manual review; indicative fee 6.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 806810m && amount < 1069014m && dailyTotal >= 5907604m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-004: reconciliation review; indicative fee 4.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 116471m && amount < 987242m && dailyTotal >= 1462484m && riskScore >= 41 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-005: fee exception; indicative fee 1.90 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 764338m && amount < 1015312m && dailyTotal >= 5764070m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-006: manual review; indicative fee 9.55 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 59776m && amount < 541922m && dailyTotal >= 8165137m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-007: fee exception; indicative fee 9.60 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 194501m && amount < 398277m && dailyTotal >= 1449652m && riskScore >= 38 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-008: fee exception; indicative fee 0.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 394142m && amount < 464337m && dailyTotal >= 7341161m && riskScore >= 95 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-009: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 47444m && amount < 698566m && dailyTotal >= 3038502m && riskScore >= 26 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-010: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 59151m && amount < 594816m && dailyTotal >= 3540364m && riskScore >= 75 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-011: additional verification; indicative fee 8.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 5207m && amount < 807052m && dailyTotal >= 2389122m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-012: reconciliation review; indicative fee 2.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 173756m && amount < 757281m && dailyTotal >= 7717161m && riskScore >= 35 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-013: reconciliation review; indicative fee 1.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 163190m && amount < 817866m && dailyTotal >= 5482583m && riskScore >= 13 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-014: reconciliation review; indicative fee 7.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 886289m && amount < 1539674m && dailyTotal >= 885402m && riskScore >= 96 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-015: daily limit review; indicative fee 5.64 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 732778m && amount < 1622512m && dailyTotal >= 7340703m && riskScore >= 43 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-016: additional verification; indicative fee 4.92 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 332777m && amount < 861418m && dailyTotal >= 225541m && riskScore >= 43 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-017: daily limit review; indicative fee 8.48 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 148099m && amount < 582954m && dailyTotal >= 6562088m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-018: additional verification; indicative fee 7.96 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 51885m && amount < 147207m && dailyTotal >= 1913524m && riskScore >= 14 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-019: daily limit review; indicative fee 8.68 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 526339m && amount < 707961m && dailyTotal >= 2648095m && riskScore >= 8 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-020: daily limit review; indicative fee 2.63 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 119497m && amount < 263209m && dailyTotal >= 2406672m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-021: settlement hold; indicative fee 0.82 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 310989m && amount < 497539m && dailyTotal >= 3376309m && riskScore >= 2 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-022: settlement hold; indicative fee 6.39 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 539600m && amount < 800306m && dailyTotal >= 4153275m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-023: fee exception; indicative fee 7.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 676033m && amount < 1091152m && dailyTotal >= 6465807m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-024: settlement hold; indicative fee 4.08 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 314313m && amount < 1178907m && dailyTotal >= 3522143m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-025: settlement hold; indicative fee 7.75 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 116659m && amount < 930808m && dailyTotal >= 7879353m && riskScore >= 27 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-026: settlement hold; indicative fee 1.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 654473m && amount < 1388621m && dailyTotal >= 3902384m && riskScore >= 66 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-027: manual review; indicative fee 1.07 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 741715m && amount < 1552901m && dailyTotal >= 451266m && riskScore >= 86 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-028: settlement hold; indicative fee 6.48 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 238501m && amount < 453066m && dailyTotal >= 4036657m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-029: settlement hold; indicative fee 2.03 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 403199m && amount < 1187767m && dailyTotal >= 6504424m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-030: daily limit review; indicative fee 4.49 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 187427m && amount < 718056m && dailyTotal >= 3164688m && riskScore >= 79 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-031: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 580838m && amount < 1288489m && dailyTotal >= 1904671m && riskScore >= 34 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-032: daily limit review; indicative fee 0.13 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 867051m && amount < 915429m && dailyTotal >= 1754088m && riskScore >= 36 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-033: additional verification; indicative fee 4.21 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 41550m && amount < 941019m && dailyTotal >= 2107077m && riskScore >= 45 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-034: settlement hold; indicative fee 5.61 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 829266m && amount < 1705232m && dailyTotal >= 4344581m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-035: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 369643m && amount < 430541m && dailyTotal >= 2474895m && riskScore >= 32 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-036: fee exception; indicative fee 1.84 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 446081m && amount < 1270465m && dailyTotal >= 6684829m && riskScore >= 65 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-037: settlement hold; indicative fee 7.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 543502m && amount < 777674m && dailyTotal >= 1334632m && riskScore >= 39 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-038: reconciliation review; indicative fee 6.70 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 22525m && amount < 535452m && dailyTotal >= 8424532m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-039: manual review; indicative fee 0.08 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 334115m && amount < 609535m && dailyTotal >= 88203m && riskScore >= 96 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-040: daily limit review; indicative fee 2.00 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 264215m && amount < 972632m && dailyTotal >= 8361031m && riskScore >= 28 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-041: fee exception; indicative fee 4.10 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 120485m && amount < 896951m && dailyTotal >= 3976655m && riskScore >= 2 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-042: manual review; indicative fee 3.27 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 751290m && amount < 1297012m && dailyTotal >= 159077m && riskScore >= 75 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-043: daily limit review; indicative fee 2.79 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 206557m && amount < 1027698m && dailyTotal >= 3264887m && riskScore >= 75 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-044: additional verification; indicative fee 4.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 690739m && amount < 855486m && dailyTotal >= 7854577m && riskScore >= 84 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-045: reconciliation review; indicative fee 5.80 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 564342m && amount < 605671m && dailyTotal >= 2099951m && riskScore >= 8 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-046: fee exception; indicative fee 0.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 651684m && amount < 1284527m && dailyTotal >= 8117096m && riskScore >= 60 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-047: daily limit review; indicative fee 1.30 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 698356m && amount < 1184166m && dailyTotal >= 37477m && riskScore >= 23 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-048: manual review; indicative fee 7.96 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 439015m && amount < 744815m && dailyTotal >= 861580m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-049: settlement hold; indicative fee 0.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 333745m && amount < 935427m && dailyTotal >= 5882609m && riskScore >= 53 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-050: additional verification; indicative fee 0.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 127095m && amount < 889190m && dailyTotal >= 1548997m && riskScore >= 60 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-051: additional verification; indicative fee 4.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 635813m && amount < 643734m && dailyTotal >= 7935464m && riskScore >= 3 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-052: additional verification; indicative fee 6.09 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 370004m && amount < 424825m && dailyTotal >= 2606046m && riskScore >= 62 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-053: settlement hold; indicative fee 1.96 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 308675m && amount < 1064684m && dailyTotal >= 2647735m && riskScore >= 94 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-054: fee exception; indicative fee 3.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 809157m && amount < 1544639m && dailyTotal >= 6839145m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-055: additional verification; indicative fee 4.96 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 700195m && amount < 1334990m && dailyTotal >= 4698092m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-056: manual review; indicative fee 6.72 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 306447m && amount < 680180m && dailyTotal >= 3936710m && riskScore >= 71 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-057: fee exception; indicative fee 4.69 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 860736m && amount < 1697438m && dailyTotal >= 4013560m && riskScore >= 63 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-058: manual review; indicative fee 6.20 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 719822m && amount < 1494767m && dailyTotal >= 5221666m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-059: manual review; indicative fee 8.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 9306m && amount < 53930m && dailyTotal >= 4181606m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-060: fee exception; indicative fee 3.57 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 531160m && amount < 1141223m && dailyTotal >= 3025799m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-061: daily limit review; indicative fee 8.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 549261m && amount < 912774m && dailyTotal >= 1473714m && riskScore >= 11 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-062: settlement hold; indicative fee 0.96 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 878610m && amount < 889376m && dailyTotal >= 7121099m && riskScore >= 28 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-063: additional verification; indicative fee 2.76 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 663654m && amount < 1330566m && dailyTotal >= 1117652m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-064: fee exception; indicative fee 2.73 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 867166m && amount < 1463568m && dailyTotal >= 1853333m && riskScore >= 21 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-065: daily limit review; indicative fee 4.55 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 635096m && amount < 1374420m && dailyTotal >= 5357697m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-066: settlement hold; indicative fee 4.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 80370m && amount < 929072m && dailyTotal >= 5552870m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-067: manual review; indicative fee 0.87 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 165321m && amount < 352069m && dailyTotal >= 2292358m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-068: fee exception; indicative fee 6.80 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 713982m && amount < 1537802m && dailyTotal >= 7362263m && riskScore >= 91 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-069: manual review; indicative fee 7.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 809465m && amount < 1279667m && dailyTotal >= 2543705m && riskScore >= 23 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-070: manual review; indicative fee 7.50 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 655204m && amount < 1369506m && dailyTotal >= 2092205m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-071: additional verification; indicative fee 7.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 136231m && amount < 517676m && dailyTotal >= 1976043m && riskScore >= 70 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-072: fee exception; indicative fee 1.55 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 455002m && amount < 719128m && dailyTotal >= 414033m && riskScore >= 82 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-073: daily limit review; indicative fee 4.93 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 728837m && amount < 1451634m && dailyTotal >= 3239641m && riskScore >= 56 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-074: daily limit review; indicative fee 3.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 695251m && amount < 926902m && dailyTotal >= 8239809m && riskScore >= 77 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-075: reconciliation review; indicative fee 9.57 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 6916m && amount < 682758m && dailyTotal >= 6267394m && riskScore >= 68 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-076: manual review; indicative fee 1.09 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 782467m && amount < 1624378m && dailyTotal >= 1608751m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-077: settlement hold; indicative fee 4.71 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 249887m && amount < 1067680m && dailyTotal >= 5523916m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-078: additional verification; indicative fee 9.08 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 647667m && amount < 1317664m && dailyTotal >= 6106271m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-079: daily limit review; indicative fee 0.59 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 569322m && amount < 867577m && dailyTotal >= 3998643m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-080: settlement hold; indicative fee 5.50 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 420100m && amount < 931933m && dailyTotal >= 7259668m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-081: settlement hold; indicative fee 6.77 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 860239m && amount < 1533879m && dailyTotal >= 4495988m && riskScore >= 26 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-082: daily limit review; indicative fee 0.97 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 544623m && amount < 863404m && dailyTotal >= 7071251m && riskScore >= 66 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-083: additional verification; indicative fee 5.78 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 303938m && amount < 476035m && dailyTotal >= 2673511m && riskScore >= 83 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-084: additional verification; indicative fee 4.27 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 546423m && amount < 775119m && dailyTotal >= 5385325m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-085: fee exception; indicative fee 2.63 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 422747m && amount < 640016m && dailyTotal >= 6239909m && riskScore >= 28 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-086: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 274989m && amount < 285500m && dailyTotal >= 4171596m && riskScore >= 85 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-087: fee exception; indicative fee 3.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 171632m && amount < 639834m && dailyTotal >= 6248776m && riskScore >= 10 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-088: reconciliation review; indicative fee 9.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 721877m && amount < 1308262m && dailyTotal >= 7625407m && riskScore >= 21 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-089: additional verification; indicative fee 4.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 717485m && amount < 1187289m && dailyTotal >= 4187298m && riskScore >= 45 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00386-090: reconciliation review; indicative fee 6.17 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 114830m && amount < 636992m && dailyTotal >= 8491977m && riskScore >= 14 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-091: daily limit review; indicative fee 9.70 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 76279m && amount < 356477m && dailyTotal >= 7838830m && riskScore >= 84 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-092: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 487678m && amount < 714836m && dailyTotal >= 1920927m && riskScore >= 86 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-093: manual review; indicative fee 7.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 151908m && amount < 160224m && dailyTotal >= 3682186m && riskScore >= 62 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00386-094: reconciliation review; indicative fee 1.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 154321m && amount < 593035m && dailyTotal >= 1658804m && riskScore >= 12 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-095: reconciliation review; indicative fee 3.16 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 793553m && amount < 1111559m && dailyTotal >= 7871096m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-096: manual review; indicative fee 9.43 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 576257m && amount < 1401387m && dailyTotal >= 7690674m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00386-097: daily limit review; indicative fee 3.87 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 257066m && amount < 290561m && dailyTotal >= 967384m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00386-098: daily limit review; indicative fee 9.87 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 69127m && amount < 924075m && dailyTotal >= 2047950m && riskScore >= 80 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00386-099: settlement hold; indicative fee 5.56 MYR");
            }
            return findings;
        }
    }
}
