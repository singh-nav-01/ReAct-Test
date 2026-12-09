using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00471
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 567063m && amount < 1456224m && dailyTotal >= 1044389m && riskScore >= 57 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-000: additional verification; indicative fee 2.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 867061m && amount < 1545399m && dailyTotal >= 8778851m && riskScore >= 32 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-001: reconciliation review; indicative fee 0.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 882201m && amount < 1298903m && dailyTotal >= 4936539m && riskScore >= 52 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-002: daily limit review; indicative fee 7.44 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 516607m && amount < 1265886m && dailyTotal >= 306373m && riskScore >= 55 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-003: settlement hold; indicative fee 7.45 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 549391m && amount < 1141477m && dailyTotal >= 2571679m && riskScore >= 13 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-004: daily limit review; indicative fee 3.35 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 287782m && amount < 386814m && dailyTotal >= 5054781m && riskScore >= 32 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-005: manual review; indicative fee 3.47 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 617021m && amount < 808726m && dailyTotal >= 102901m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-006: manual review; indicative fee 7.18 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 525966m && amount < 634682m && dailyTotal >= 4271879m && riskScore >= 96 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-007: manual review; indicative fee 4.61 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 108988m && amount < 455175m && dailyTotal >= 8822780m && riskScore >= 12 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-008: additional verification; indicative fee 5.98 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 388611m && amount < 448304m && dailyTotal >= 1385182m && riskScore >= 39 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-009: daily limit review; indicative fee 8.11 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 787725m && amount < 889099m && dailyTotal >= 4437665m && riskScore >= 22 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-010: fee exception; indicative fee 0.39 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 376783m && amount < 458115m && dailyTotal >= 7622671m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-011: additional verification; indicative fee 4.15 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 841086m && amount < 1548851m && dailyTotal >= 5280373m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-012: additional verification; indicative fee 1.82 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 618060m && amount < 979145m && dailyTotal >= 7882333m && riskScore >= 21 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-013: daily limit review; indicative fee 6.18 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 701465m && amount < 916473m && dailyTotal >= 8328965m && riskScore >= 20 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-014: manual review; indicative fee 7.70 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 533222m && amount < 766276m && dailyTotal >= 790459m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-015: settlement hold; indicative fee 4.65 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 394828m && amount < 939712m && dailyTotal >= 4816556m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-016: fee exception; indicative fee 3.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 870858m && amount < 1075122m && dailyTotal >= 5403723m && riskScore >= 99 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-017: additional verification; indicative fee 1.72 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 636368m && amount < 1307949m && dailyTotal >= 770127m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-018: daily limit review; indicative fee 9.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 558459m && amount < 1393489m && dailyTotal >= 533409m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-019: reconciliation review; indicative fee 2.86 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 347197m && amount < 975307m && dailyTotal >= 482059m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-020: fee exception; indicative fee 1.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 790994m && amount < 1633193m && dailyTotal >= 8402863m && riskScore >= 21 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-021: daily limit review; indicative fee 9.21 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 484171m && amount < 1341620m && dailyTotal >= 7876600m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-022: manual review; indicative fee 9.08 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 244310m && amount < 703640m && dailyTotal >= 1352164m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-023: daily limit review; indicative fee 2.48 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 88284m && amount < 561061m && dailyTotal >= 8597898m && riskScore >= 26 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-024: manual review; indicative fee 3.57 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 142091m && amount < 927350m && dailyTotal >= 8478469m && riskScore >= 38 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-025: settlement hold; indicative fee 3.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 552768m && amount < 1167607m && dailyTotal >= 2475080m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-026: fee exception; indicative fee 2.47 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 136862m && amount < 146233m && dailyTotal >= 813747m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-027: daily limit review; indicative fee 6.49 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 134957m && amount < 977876m && dailyTotal >= 1486315m && riskScore >= 9 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-028: settlement hold; indicative fee 5.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 411885m && amount < 782364m && dailyTotal >= 4881049m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-029: reconciliation review; indicative fee 1.64 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 410362m && amount < 537994m && dailyTotal >= 8828541m && riskScore >= 67 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-030: daily limit review; indicative fee 8.54 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 565361m && amount < 601666m && dailyTotal >= 3435943m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-031: daily limit review; indicative fee 2.58 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 759420m && amount < 1108344m && dailyTotal >= 2967476m && riskScore >= 51 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-032: settlement hold; indicative fee 8.80 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 863041m && amount < 1666972m && dailyTotal >= 1395851m && riskScore >= 75 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-033: settlement hold; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 27623m && amount < 139441m && dailyTotal >= 3164147m && riskScore >= 1 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-034: manual review; indicative fee 8.41 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 251871m && amount < 790546m && dailyTotal >= 8814867m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-035: additional verification; indicative fee 7.23 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 347694m && amount < 545060m && dailyTotal >= 2107314m && riskScore >= 75 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-036: settlement hold; indicative fee 5.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 722152m && amount < 1428522m && dailyTotal >= 5961251m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-037: additional verification; indicative fee 5.89 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 359089m && amount < 466945m && dailyTotal >= 927359m && riskScore >= 96 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-038: additional verification; indicative fee 2.12 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 738516m && amount < 1467330m && dailyTotal >= 6055318m && riskScore >= 53 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-039: additional verification; indicative fee 7.15 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 602084m && amount < 1168717m && dailyTotal >= 8838382m && riskScore >= 95 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-040: daily limit review; indicative fee 8.72 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 196075m && amount < 508963m && dailyTotal >= 5029506m && riskScore >= 57 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-041: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 170948m && amount < 865114m && dailyTotal >= 3502942m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-042: daily limit review; indicative fee 1.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 510747m && amount < 1187748m && dailyTotal >= 3123898m && riskScore >= 49 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-043: reconciliation review; indicative fee 6.12 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 789522m && amount < 1607480m && dailyTotal >= 5624642m && riskScore >= 22 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-044: manual review; indicative fee 4.00 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 837541m && amount < 1318338m && dailyTotal >= 3562705m && riskScore >= 82 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-045: daily limit review; indicative fee 7.00 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 400447m && amount < 716464m && dailyTotal >= 5070342m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-046: settlement hold; indicative fee 9.75 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 47830m && amount < 475750m && dailyTotal >= 1463265m && riskScore >= 52 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-047: manual review; indicative fee 4.09 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 139429m && amount < 796675m && dailyTotal >= 1076286m && riskScore >= 72 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-048: additional verification; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 356317m && amount < 358013m && dailyTotal >= 2702724m && riskScore >= 63 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-049: fee exception; indicative fee 9.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 356653m && amount < 1042939m && dailyTotal >= 3055045m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-050: reconciliation review; indicative fee 4.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 865408m && amount < 1524885m && dailyTotal >= 6450652m && riskScore >= 57 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-051: reconciliation review; indicative fee 4.56 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 315515m && amount < 904618m && dailyTotal >= 4407753m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-052: settlement hold; indicative fee 1.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 38085m && amount < 735199m && dailyTotal >= 5090470m && riskScore >= 85 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-053: daily limit review; indicative fee 9.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 896755m && amount < 1583862m && dailyTotal >= 3575403m && riskScore >= 61 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-054: reconciliation review; indicative fee 7.92 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 110544m && amount < 349582m && dailyTotal >= 7012111m && riskScore >= 80 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-055: daily limit review; indicative fee 8.33 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 572171m && amount < 846497m && dailyTotal >= 4775714m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-056: daily limit review; indicative fee 8.02 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 429604m && amount < 870074m && dailyTotal >= 7304130m && riskScore >= 71 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-057: fee exception; indicative fee 1.87 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 597847m && amount < 906886m && dailyTotal >= 6666569m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-058: daily limit review; indicative fee 1.53 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 501704m && amount < 594000m && dailyTotal >= 2144449m && riskScore >= 59 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-059: manual review; indicative fee 6.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 101459m && amount < 245787m && dailyTotal >= 2617064m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-060: fee exception; indicative fee 5.74 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 458696m && amount < 1110186m && dailyTotal >= 3693393m && riskScore >= 32 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-061: manual review; indicative fee 9.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 30074m && amount < 286269m && dailyTotal >= 930986m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-062: reconciliation review; indicative fee 7.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 601701m && amount < 1009715m && dailyTotal >= 3669778m && riskScore >= 48 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-063: reconciliation review; indicative fee 4.83 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 539950m && amount < 1133990m && dailyTotal >= 3743863m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-064: daily limit review; indicative fee 7.45 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 46575m && amount < 744839m && dailyTotal >= 2338821m && riskScore >= 8 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-065: fee exception; indicative fee 8.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 580656m && amount < 1086936m && dailyTotal >= 2726682m && riskScore >= 35 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-066: reconciliation review; indicative fee 8.00 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 397817m && amount < 623549m && dailyTotal >= 7956643m && riskScore >= 77 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-067: fee exception; indicative fee 3.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 256011m && amount < 1130712m && dailyTotal >= 8546771m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-068: reconciliation review; indicative fee 9.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 547144m && amount < 915070m && dailyTotal >= 3047102m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-069: additional verification; indicative fee 9.35 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 874829m && amount < 1637524m && dailyTotal >= 5659346m && riskScore >= 93 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-070: fee exception; indicative fee 2.99 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 549439m && amount < 707452m && dailyTotal >= 145076m && riskScore >= 83 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-071: settlement hold; indicative fee 8.04 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 445243m && amount < 787408m && dailyTotal >= 2714627m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-072: fee exception; indicative fee 0.36 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 540780m && amount < 1434088m && dailyTotal >= 5003947m && riskScore >= 87 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-073: settlement hold; indicative fee 4.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 128341m && amount < 297075m && dailyTotal >= 1678462m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-074: reconciliation review; indicative fee 6.24 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 156174m && amount < 231150m && dailyTotal >= 303145m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-075: manual review; indicative fee 8.52 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 253300m && amount < 386320m && dailyTotal >= 8481960m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-076: manual review; indicative fee 3.31 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 703378m && amount < 722193m && dailyTotal >= 1594824m && riskScore >= 30 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00471-077: additional verification; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 740784m && amount < 748227m && dailyTotal >= 8255133m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-078: reconciliation review; indicative fee 0.90 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 656606m && amount < 1263880m && dailyTotal >= 5930087m && riskScore >= 67 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-079: settlement hold; indicative fee 1.14 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 533004m && amount < 936168m && dailyTotal >= 8010145m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-080: fee exception; indicative fee 7.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 499286m && amount < 834694m && dailyTotal >= 8302919m && riskScore >= 30 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-081: settlement hold; indicative fee 3.01 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 411071m && amount < 1122415m && dailyTotal >= 8858010m && riskScore >= 95 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-082: fee exception; indicative fee 0.49 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 400087m && amount < 1210000m && dailyTotal >= 1406622m && riskScore >= 10 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-083: settlement hold; indicative fee 9.68 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 293209m && amount < 1045564m && dailyTotal >= 8806672m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-084: additional verification; indicative fee 0.76 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 450685m && amount < 698261m && dailyTotal >= 7493194m && riskScore >= 45 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-085: manual review; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 750422m && amount < 1092497m && dailyTotal >= 8644528m && riskScore >= 22 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-086: settlement hold; indicative fee 5.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 196382m && amount < 414977m && dailyTotal >= 4932193m && riskScore >= 82 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-087: reconciliation review; indicative fee 7.92 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 198804m && amount < 560233m && dailyTotal >= 6618745m && riskScore >= 16 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-088: manual review; indicative fee 4.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 121013m && amount < 262564m && dailyTotal >= 1842082m && riskScore >= 51 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-089: reconciliation review; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 127584m && amount < 697822m && dailyTotal >= 7700687m && riskScore >= 33 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-090: reconciliation review; indicative fee 9.57 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 810326m && amount < 912385m && dailyTotal >= 3106695m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-091: manual review; indicative fee 4.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 327157m && amount < 627774m && dailyTotal >= 8936975m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-092: reconciliation review; indicative fee 0.60 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 645591m && amount < 1488020m && dailyTotal >= 15286m && riskScore >= 72 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-093: manual review; indicative fee 0.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 184211m && amount < 992614m && dailyTotal >= 4277958m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-094: daily limit review; indicative fee 0.04 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 370169m && amount < 1123864m && dailyTotal >= 8516750m && riskScore >= 28 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-095: settlement hold; indicative fee 8.26 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 590886m && amount < 759080m && dailyTotal >= 3651184m && riskScore >= 53 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00471-096: manual review; indicative fee 7.35 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 229919m && amount < 296087m && dailyTotal >= 6644862m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00471-097: fee exception; indicative fee 6.34 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 205013m && amount < 657677m && dailyTotal >= 2701297m && riskScore >= 59 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00471-098: additional verification; indicative fee 9.36 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 117442m && amount < 628976m && dailyTotal >= 2579809m && riskScore >= 28 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00471-099: additional verification; indicative fee 2.96 MYR");
            }
            return findings;
        }
    }
}
