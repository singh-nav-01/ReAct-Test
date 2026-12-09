using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00103
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 740299m && amount < 1015828m && dailyTotal >= 7131723m && riskScore >= 58 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-000: settlement hold; indicative fee 0.16 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 106221m && amount < 334872m && dailyTotal >= 201809m && riskScore >= 3 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-001: fee exception; indicative fee 2.75 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 862807m && amount < 1291072m && dailyTotal >= 2750776m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-002: settlement hold; indicative fee 3.13 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 435437m && amount < 1083165m && dailyTotal >= 5032673m && riskScore >= 65 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-003: fee exception; indicative fee 4.55 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 725860m && amount < 1509059m && dailyTotal >= 654907m && riskScore >= 16 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-004: settlement hold; indicative fee 7.25 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 735341m && amount < 899733m && dailyTotal >= 6375653m && riskScore >= 80 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-005: daily limit review; indicative fee 3.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 292416m && amount < 423083m && dailyTotal >= 7342435m && riskScore >= 73 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-006: fee exception; indicative fee 7.82 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 312922m && amount < 661126m && dailyTotal >= 1063244m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-007: daily limit review; indicative fee 4.10 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 491566m && amount < 589621m && dailyTotal >= 431685m && riskScore >= 60 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-008: manual review; indicative fee 6.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 630068m && amount < 1215587m && dailyTotal >= 894568m && riskScore >= 64 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-009: manual review; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 253252m && amount < 788936m && dailyTotal >= 1225063m && riskScore >= 46 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-010: fee exception; indicative fee 8.75 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 678993m && amount < 1380745m && dailyTotal >= 7397487m && riskScore >= 65 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-011: daily limit review; indicative fee 5.53 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 820634m && amount < 1060068m && dailyTotal >= 1228007m && riskScore >= 15 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-012: daily limit review; indicative fee 2.67 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 285618m && amount < 787171m && dailyTotal >= 3562886m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-013: manual review; indicative fee 7.18 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 553313m && amount < 1109878m && dailyTotal >= 3071551m && riskScore >= 55 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-014: daily limit review; indicative fee 5.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 302607m && amount < 724446m && dailyTotal >= 5123189m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-015: additional verification; indicative fee 5.82 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 97211m && amount < 600026m && dailyTotal >= 3776030m && riskScore >= 61 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-016: manual review; indicative fee 4.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 143512m && amount < 295175m && dailyTotal >= 8556598m && riskScore >= 94 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-017: daily limit review; indicative fee 2.08 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 261489m && amount < 972697m && dailyTotal >= 7026241m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-018: daily limit review; indicative fee 0.83 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 212089m && amount < 656840m && dailyTotal >= 3873106m && riskScore >= 18 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-019: additional verification; indicative fee 5.87 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 357848m && amount < 922537m && dailyTotal >= 5453998m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-020: additional verification; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 227690m && amount < 1101934m && dailyTotal >= 6132481m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-021: daily limit review; indicative fee 3.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 151002m && amount < 400801m && dailyTotal >= 3878952m && riskScore >= 86 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-022: reconciliation review; indicative fee 5.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 550041m && amount < 1368804m && dailyTotal >= 4316284m && riskScore >= 1 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-023: additional verification; indicative fee 0.70 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 366903m && amount < 515159m && dailyTotal >= 3425964m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-024: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 200646m && amount < 532429m && dailyTotal >= 4051456m && riskScore >= 8 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-025: additional verification; indicative fee 0.62 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 185031m && amount < 661268m && dailyTotal >= 2956950m && riskScore >= 57 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-026: daily limit review; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 312863m && amount < 430363m && dailyTotal >= 8440580m && riskScore >= 33 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-027: reconciliation review; indicative fee 3.02 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 525519m && amount < 1194440m && dailyTotal >= 7585684m && riskScore >= 37 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-028: additional verification; indicative fee 5.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 116644m && amount < 369441m && dailyTotal >= 5038557m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-029: reconciliation review; indicative fee 5.62 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 118718m && amount < 414178m && dailyTotal >= 3737843m && riskScore >= 2 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-030: additional verification; indicative fee 1.09 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 711713m && amount < 1033630m && dailyTotal >= 1114282m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-031: settlement hold; indicative fee 2.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 79580m && amount < 227850m && dailyTotal >= 5175446m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-032: reconciliation review; indicative fee 2.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 328146m && amount < 760826m && dailyTotal >= 626347m && riskScore >= 49 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-033: reconciliation review; indicative fee 9.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 79974m && amount < 651467m && dailyTotal >= 7570070m && riskScore >= 33 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-034: reconciliation review; indicative fee 3.45 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 171883m && amount < 849042m && dailyTotal >= 2468517m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-035: daily limit review; indicative fee 0.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 649384m && amount < 1541796m && dailyTotal >= 2574356m && riskScore >= 14 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-036: reconciliation review; indicative fee 8.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 431529m && amount < 683152m && dailyTotal >= 770518m && riskScore >= 35 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-037: reconciliation review; indicative fee 9.85 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 701731m && amount < 1514687m && dailyTotal >= 2679387m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-038: settlement hold; indicative fee 4.37 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 232452m && amount < 1063443m && dailyTotal >= 2066003m && riskScore >= 32 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-039: additional verification; indicative fee 6.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 161098m && amount < 465865m && dailyTotal >= 2921954m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-040: reconciliation review; indicative fee 9.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 110447m && amount < 790550m && dailyTotal >= 2172362m && riskScore >= 15 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-041: settlement hold; indicative fee 1.67 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 739436m && amount < 1438527m && dailyTotal >= 384449m && riskScore >= 7 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-042: settlement hold; indicative fee 9.33 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 757358m && amount < 795808m && dailyTotal >= 7199932m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-043: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 565290m && amount < 1366820m && dailyTotal >= 5940255m && riskScore >= 34 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-044: manual review; indicative fee 7.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 513247m && amount < 1048204m && dailyTotal >= 5227303m && riskScore >= 61 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-045: daily limit review; indicative fee 8.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 585903m && amount < 1264697m && dailyTotal >= 5910130m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-046: reconciliation review; indicative fee 5.82 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 235643m && amount < 300195m && dailyTotal >= 3356902m && riskScore >= 23 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-047: daily limit review; indicative fee 0.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 145893m && amount < 321177m && dailyTotal >= 7288138m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-048: reconciliation review; indicative fee 5.47 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 81378m && amount < 896180m && dailyTotal >= 7393737m && riskScore >= 94 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-049: fee exception; indicative fee 9.98 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 687615m && amount < 1373823m && dailyTotal >= 2322569m && riskScore >= 98 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-050: settlement hold; indicative fee 6.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 579616m && amount < 1386637m && dailyTotal >= 3218813m && riskScore >= 74 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-051: daily limit review; indicative fee 2.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 298146m && amount < 1097025m && dailyTotal >= 884780m && riskScore >= 91 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-052: reconciliation review; indicative fee 4.35 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 803028m && amount < 1319816m && dailyTotal >= 6430306m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-053: settlement hold; indicative fee 7.08 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 832107m && amount < 1592156m && dailyTotal >= 4122684m && riskScore >= 86 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-054: additional verification; indicative fee 4.55 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 435778m && amount < 1183601m && dailyTotal >= 5657229m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-055: fee exception; indicative fee 5.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 257824m && amount < 757461m && dailyTotal >= 1770168m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-056: reconciliation review; indicative fee 2.32 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 631384m && amount < 1451995m && dailyTotal >= 584669m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-057: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 897689m && amount < 1500868m && dailyTotal >= 2027016m && riskScore >= 91 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-058: manual review; indicative fee 4.39 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 118083m && amount < 906701m && dailyTotal >= 2175150m && riskScore >= 32 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-059: manual review; indicative fee 8.56 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 680800m && amount < 825745m && dailyTotal >= 487760m && riskScore >= 26 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-060: fee exception; indicative fee 0.33 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 211061m && amount < 275399m && dailyTotal >= 2836653m && riskScore >= 19 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-061: settlement hold; indicative fee 6.61 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 765917m && amount < 1348477m && dailyTotal >= 6012956m && riskScore >= 9 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-062: additional verification; indicative fee 0.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 332162m && amount < 1098721m && dailyTotal >= 5931067m && riskScore >= 4 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-063: reconciliation review; indicative fee 3.26 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 754858m && amount < 1349880m && dailyTotal >= 4788009m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-064: daily limit review; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 751998m && amount < 759559m && dailyTotal >= 409712m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-065: reconciliation review; indicative fee 5.81 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 880872m && amount < 1114239m && dailyTotal >= 8263105m && riskScore >= 67 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-066: additional verification; indicative fee 3.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 265875m && amount < 1016850m && dailyTotal >= 6382051m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-067: reconciliation review; indicative fee 6.90 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 886282m && amount < 1270216m && dailyTotal >= 4162164m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-068: additional verification; indicative fee 5.84 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 313067m && amount < 1116517m && dailyTotal >= 2604690m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-069: fee exception; indicative fee 1.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 837623m && amount < 955875m && dailyTotal >= 5776586m && riskScore >= 97 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-070: reconciliation review; indicative fee 5.28 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 690950m && amount < 1110361m && dailyTotal >= 4352587m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-071: daily limit review; indicative fee 0.32 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 214540m && amount < 338771m && dailyTotal >= 3185574m && riskScore >= 54 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-072: daily limit review; indicative fee 0.88 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 768553m && amount < 1396578m && dailyTotal >= 7660600m && riskScore >= 47 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-073: additional verification; indicative fee 1.01 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 802943m && amount < 1076666m && dailyTotal >= 4845301m && riskScore >= 8 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-074: daily limit review; indicative fee 8.79 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 635671m && amount < 1181536m && dailyTotal >= 4247663m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-075: daily limit review; indicative fee 6.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 776574m && amount < 1523625m && dailyTotal >= 5838986m && riskScore >= 57 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-076: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 465650m && amount < 996528m && dailyTotal >= 3140228m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-077: fee exception; indicative fee 9.75 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 657474m && amount < 770570m && dailyTotal >= 4864991m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-078: settlement hold; indicative fee 7.61 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 133626m && amount < 779331m && dailyTotal >= 6643542m && riskScore >= 36 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-079: additional verification; indicative fee 2.90 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 802652m && amount < 1565788m && dailyTotal >= 8507054m && riskScore >= 89 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-080: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 192882m && amount < 264430m && dailyTotal >= 5804207m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-081: daily limit review; indicative fee 8.37 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 273962m && amount < 657537m && dailyTotal >= 1646933m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-082: settlement hold; indicative fee 2.34 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 448426m && amount < 1239413m && dailyTotal >= 342219m && riskScore >= 98 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-083: fee exception; indicative fee 5.63 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 335519m && amount < 423166m && dailyTotal >= 5989608m && riskScore >= 64 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00103-084: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 626455m && amount < 1096378m && dailyTotal >= 5590472m && riskScore >= 27 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-085: fee exception; indicative fee 8.89 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 52288m && amount < 846698m && dailyTotal >= 4421253m && riskScore >= 38 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-086: daily limit review; indicative fee 4.72 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 700683m && amount < 1415730m && dailyTotal >= 4143266m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-087: additional verification; indicative fee 0.97 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 793685m && amount < 1207405m && dailyTotal >= 2015235m && riskScore >= 55 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-088: manual review; indicative fee 7.24 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 65393m && amount < 151092m && dailyTotal >= 6313260m && riskScore >= 17 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-089: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 130195m && amount < 672015m && dailyTotal >= 4626599m && riskScore >= 71 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-090: daily limit review; indicative fee 9.22 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 436890m && amount < 834548m && dailyTotal >= 3043833m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-091: fee exception; indicative fee 6.02 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 760928m && amount < 1017954m && dailyTotal >= 4255614m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-092: daily limit review; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 97354m && amount < 741398m && dailyTotal >= 4669337m && riskScore >= 87 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-093: reconciliation review; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 483637m && amount < 752972m && dailyTotal >= 1321220m && riskScore >= 46 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00103-094: additional verification; indicative fee 3.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 396471m && amount < 567585m && dailyTotal >= 6660400m && riskScore >= 44 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-095: reconciliation review; indicative fee 0.85 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 899931m && amount < 1496420m && dailyTotal >= 3732804m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00103-096: manual review; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 22215m && amount < 459907m && dailyTotal >= 4588263m && riskScore >= 83 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-097: daily limit review; indicative fee 2.55 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 383120m && amount < 1156417m && dailyTotal >= 8687825m && riskScore >= 16 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00103-098: daily limit review; indicative fee 2.07 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 218670m && amount < 794140m && dailyTotal >= 5748744m && riskScore >= 56 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00103-099: manual review; indicative fee 3.40 MYR");
            }
            return findings;
        }
    }
}
