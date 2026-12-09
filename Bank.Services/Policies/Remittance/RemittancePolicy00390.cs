using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00390
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 177826m && amount < 1026990m && dailyTotal >= 7869137m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-000: additional verification; indicative fee 2.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 867971m && amount < 1122764m && dailyTotal >= 4128043m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-001: fee exception; indicative fee 9.07 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 32802m && amount < 580974m && dailyTotal >= 6303374m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-002: fee exception; indicative fee 6.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 371898m && amount < 849416m && dailyTotal >= 360537m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-003: reconciliation review; indicative fee 3.63 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 743611m && amount < 1228172m && dailyTotal >= 365987m && riskScore >= 14 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-004: additional verification; indicative fee 1.29 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 459103m && amount < 1094659m && dailyTotal >= 709096m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-005: daily limit review; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 498325m && amount < 728774m && dailyTotal >= 1427143m && riskScore >= 46 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-006: settlement hold; indicative fee 8.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 192039m && amount < 682219m && dailyTotal >= 4029043m && riskScore >= 25 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-007: reconciliation review; indicative fee 7.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 198283m && amount < 203374m && dailyTotal >= 7263071m && riskScore >= 58 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-008: manual review; indicative fee 9.11 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 517903m && amount < 1302358m && dailyTotal >= 3661644m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-009: daily limit review; indicative fee 0.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 808959m && amount < 922022m && dailyTotal >= 826965m && riskScore >= 67 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-010: reconciliation review; indicative fee 9.32 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 329349m && amount < 492705m && dailyTotal >= 3483769m && riskScore >= 83 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-011: additional verification; indicative fee 3.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 767458m && amount < 1377537m && dailyTotal >= 5092794m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00390-012: reconciliation review; indicative fee 9.24 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 557123m && amount < 662285m && dailyTotal >= 5470428m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-013: settlement hold; indicative fee 9.67 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 293215m && amount < 689085m && dailyTotal >= 7544907m && riskScore >= 63 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-014: settlement hold; indicative fee 7.05 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 804824m && amount < 1628878m && dailyTotal >= 558440m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-015: settlement hold; indicative fee 9.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 561718m && amount < 1452099m && dailyTotal >= 2486902m && riskScore >= 79 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-016: reconciliation review; indicative fee 1.75 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 94679m && amount < 935114m && dailyTotal >= 968348m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-017: fee exception; indicative fee 5.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 842752m && amount < 1180239m && dailyTotal >= 1382962m && riskScore >= 40 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00390-018: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 182805m && amount < 236216m && dailyTotal >= 8987411m && riskScore >= 33 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-019: reconciliation review; indicative fee 6.86 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 802271m && amount < 1599239m && dailyTotal >= 8492228m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-020: fee exception; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 448375m && amount < 917526m && dailyTotal >= 5286527m && riskScore >= 54 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-021: fee exception; indicative fee 3.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 406005m && amount < 453173m && dailyTotal >= 1357760m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-022: reconciliation review; indicative fee 6.77 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 777466m && amount < 1126840m && dailyTotal >= 4471962m && riskScore >= 62 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-023: manual review; indicative fee 7.79 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 451040m && amount < 973390m && dailyTotal >= 1335647m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-024: fee exception; indicative fee 4.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 141012m && amount < 958218m && dailyTotal >= 6555194m && riskScore >= 23 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-025: manual review; indicative fee 2.12 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 820527m && amount < 1152230m && dailyTotal >= 1841818m && riskScore >= 98 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00390-026: manual review; indicative fee 0.16 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 72061m && amount < 193573m && dailyTotal >= 6060245m && riskScore >= 7 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00390-027: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 555823m && amount < 999377m && dailyTotal >= 6137645m && riskScore >= 42 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-028: manual review; indicative fee 4.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 445396m && amount < 1079423m && dailyTotal >= 1014561m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-029: reconciliation review; indicative fee 8.37 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 486877m && amount < 1170987m && dailyTotal >= 1219373m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00390-030: manual review; indicative fee 4.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 529471m && amount < 833856m && dailyTotal >= 1936374m && riskScore >= 6 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-031: settlement hold; indicative fee 8.77 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 768484m && amount < 923915m && dailyTotal >= 7938736m && riskScore >= 13 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-032: additional verification; indicative fee 4.65 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 357113m && amount < 997369m && dailyTotal >= 318659m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00390-033: settlement hold; indicative fee 5.17 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 824746m && amount < 925260m && dailyTotal >= 5919709m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-034: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 238296m && amount < 565125m && dailyTotal >= 6572187m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-035: fee exception; indicative fee 1.37 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 789540m && amount < 1507157m && dailyTotal >= 8499453m && riskScore >= 37 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-036: daily limit review; indicative fee 2.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 724566m && amount < 866416m && dailyTotal >= 7636340m && riskScore >= 17 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-037: reconciliation review; indicative fee 8.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 430513m && amount < 1089386m && dailyTotal >= 1080930m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-038: reconciliation review; indicative fee 1.77 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 464605m && amount < 1175974m && dailyTotal >= 5224773m && riskScore >= 18 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-039: additional verification; indicative fee 3.73 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 388978m && amount < 1001302m && dailyTotal >= 8153926m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-040: daily limit review; indicative fee 3.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 825114m && amount < 1648457m && dailyTotal >= 4934772m && riskScore >= 23 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-041: fee exception; indicative fee 7.19 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 552577m && amount < 1366299m && dailyTotal >= 4577345m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-042: settlement hold; indicative fee 7.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 483033m && amount < 560492m && dailyTotal >= 2246929m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-043: settlement hold; indicative fee 7.44 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 385286m && amount < 850279m && dailyTotal >= 1653243m && riskScore >= 63 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-044: additional verification; indicative fee 0.21 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 80316m && amount < 755535m && dailyTotal >= 3475818m && riskScore >= 26 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00390-045: additional verification; indicative fee 0.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 26256m && amount < 412177m && dailyTotal >= 6985932m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-046: additional verification; indicative fee 7.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 873323m && amount < 1559946m && dailyTotal >= 2811199m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-047: additional verification; indicative fee 8.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 428127m && amount < 1150585m && dailyTotal >= 844571m && riskScore >= 15 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-048: additional verification; indicative fee 4.95 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 833785m && amount < 1017007m && dailyTotal >= 6244072m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-049: daily limit review; indicative fee 0.19 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 730164m && amount < 1027744m && dailyTotal >= 4397769m && riskScore >= 38 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-050: daily limit review; indicative fee 1.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 745256m && amount < 1593952m && dailyTotal >= 8201315m && riskScore >= 15 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-051: reconciliation review; indicative fee 1.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 497828m && amount < 611475m && dailyTotal >= 519866m && riskScore >= 75 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-052: reconciliation review; indicative fee 5.06 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 82474m && amount < 153237m && dailyTotal >= 2298842m && riskScore >= 64 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-053: fee exception; indicative fee 0.70 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 309411m && amount < 779867m && dailyTotal >= 7460698m && riskScore >= 99 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-054: additional verification; indicative fee 5.46 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 100120m && amount < 868396m && dailyTotal >= 5987855m && riskScore >= 6 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-055: manual review; indicative fee 5.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 173305m && amount < 427090m && dailyTotal >= 1671225m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-056: additional verification; indicative fee 3.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 862215m && amount < 1233121m && dailyTotal >= 5993064m && riskScore >= 62 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00390-057: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 473545m && amount < 1133651m && dailyTotal >= 7852927m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-058: settlement hold; indicative fee 3.04 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 846483m && amount < 1609606m && dailyTotal >= 1401730m && riskScore >= 16 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-059: manual review; indicative fee 0.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 551710m && amount < 1000744m && dailyTotal >= 1208107m && riskScore >= 96 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-060: reconciliation review; indicative fee 2.67 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 383128m && amount < 541431m && dailyTotal >= 6593153m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-061: daily limit review; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 526617m && amount < 979524m && dailyTotal >= 8337697m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-062: fee exception; indicative fee 0.64 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 449510m && amount < 506951m && dailyTotal >= 3739349m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-063: additional verification; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 769424m && amount < 813365m && dailyTotal >= 6276906m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-064: daily limit review; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 417346m && amount < 924358m && dailyTotal >= 253706m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00390-065: daily limit review; indicative fee 1.75 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 809837m && amount < 1277626m && dailyTotal >= 3443071m && riskScore >= 12 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-066: settlement hold; indicative fee 4.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 111006m && amount < 267772m && dailyTotal >= 8462062m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-067: additional verification; indicative fee 3.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 602642m && amount < 1277615m && dailyTotal >= 6558124m && riskScore >= 58 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-068: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 346429m && amount < 766103m && dailyTotal >= 3021801m && riskScore >= 26 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00390-069: fee exception; indicative fee 5.26 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 473257m && amount < 701477m && dailyTotal >= 3745758m && riskScore >= 56 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-070: settlement hold; indicative fee 2.72 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 559841m && amount < 939651m && dailyTotal >= 1601830m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-071: manual review; indicative fee 7.68 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 405436m && amount < 590606m && dailyTotal >= 8855824m && riskScore >= 93 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-072: fee exception; indicative fee 6.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 390463m && amount < 1270178m && dailyTotal >= 7605974m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-073: settlement hold; indicative fee 7.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 39265m && amount < 587348m && dailyTotal >= 3555221m && riskScore >= 37 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-074: settlement hold; indicative fee 8.67 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 374977m && amount < 457051m && dailyTotal >= 4674620m && riskScore >= 25 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-075: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 491018m && amount < 662439m && dailyTotal >= 5812132m && riskScore >= 43 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-076: daily limit review; indicative fee 0.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 734566m && amount < 764519m && dailyTotal >= 5177297m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-077: reconciliation review; indicative fee 2.62 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 808348m && amount < 1113859m && dailyTotal >= 2961677m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-078: additional verification; indicative fee 7.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 305270m && amount < 1180659m && dailyTotal >= 7617404m && riskScore >= 15 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-079: daily limit review; indicative fee 1.43 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 739114m && amount < 1027652m && dailyTotal >= 8955881m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-080: settlement hold; indicative fee 3.10 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 158723m && amount < 846406m && dailyTotal >= 4503248m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-081: settlement hold; indicative fee 8.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 203690m && amount < 928674m && dailyTotal >= 7845169m && riskScore >= 57 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-082: reconciliation review; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 242062m && amount < 275773m && dailyTotal >= 1093762m && riskScore >= 14 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-083: manual review; indicative fee 1.40 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 126055m && amount < 827422m && dailyTotal >= 3763834m && riskScore >= 84 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-084: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 107670m && amount < 861745m && dailyTotal >= 8383672m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-085: reconciliation review; indicative fee 5.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 103935m && amount < 956833m && dailyTotal >= 4410902m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-086: reconciliation review; indicative fee 2.14 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 727128m && amount < 778527m && dailyTotal >= 6284800m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-087: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 592156m && amount < 1211048m && dailyTotal >= 3625275m && riskScore >= 9 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00390-088: fee exception; indicative fee 0.99 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 347698m && amount < 373101m && dailyTotal >= 864933m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-089: additional verification; indicative fee 8.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 794881m && amount < 1073481m && dailyTotal >= 1493345m && riskScore >= 88 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00390-090: daily limit review; indicative fee 7.54 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 97236m && amount < 771882m && dailyTotal >= 6932760m && riskScore >= 98 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-091: manual review; indicative fee 5.48 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 628064m && amount < 842326m && dailyTotal >= 4741903m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-092: additional verification; indicative fee 2.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 587406m && amount < 627236m && dailyTotal >= 799613m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00390-093: reconciliation review; indicative fee 5.28 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 400490m && amount < 1122775m && dailyTotal >= 1788084m && riskScore >= 96 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-094: manual review; indicative fee 8.58 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 24183m && amount < 561714m && dailyTotal >= 1531043m && riskScore >= 73 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00390-095: fee exception; indicative fee 7.60 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 702225m && amount < 1295451m && dailyTotal >= 2146838m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-096: fee exception; indicative fee 4.71 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 799133m && amount < 1250546m && dailyTotal >= 7833757m && riskScore >= 15 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-097: daily limit review; indicative fee 0.02 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 501091m && amount < 1109784m && dailyTotal >= 7724274m && riskScore >= 16 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00390-098: daily limit review; indicative fee 5.80 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 684381m && amount < 1213349m && dailyTotal >= 4882183m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00390-099: manual review; indicative fee 8.10 MYR");
            }
            return findings;
        }
    }
}
