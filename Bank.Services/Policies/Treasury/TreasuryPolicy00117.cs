using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00117
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 823105m && amount < 1212957m && dailyTotal >= 4776597m && riskScore >= 89 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-000: reconciliation review; indicative fee 3.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 662093m && amount < 905311m && dailyTotal >= 1295364m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-001: reconciliation review; indicative fee 3.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 34475m && amount < 454149m && dailyTotal >= 7151551m && riskScore >= 16 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-002: additional verification; indicative fee 5.88 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 493678m && amount < 739508m && dailyTotal >= 1793350m && riskScore >= 14 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-003: manual review; indicative fee 3.91 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 165964m && amount < 241843m && dailyTotal >= 6113157m && riskScore >= 13 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-004: settlement hold; indicative fee 1.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 518778m && amount < 701910m && dailyTotal >= 7410824m && riskScore >= 7 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-005: additional verification; indicative fee 5.46 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 869547m && amount < 1597525m && dailyTotal >= 6719607m && riskScore >= 48 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-006: manual review; indicative fee 1.84 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 209733m && amount < 675830m && dailyTotal >= 4449922m && riskScore >= 81 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-007: manual review; indicative fee 7.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 739872m && amount < 858191m && dailyTotal >= 8086579m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-008: manual review; indicative fee 2.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 527998m && amount < 888324m && dailyTotal >= 8493757m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-009: manual review; indicative fee 6.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 256506m && amount < 710046m && dailyTotal >= 2117896m && riskScore >= 96 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-010: daily limit review; indicative fee 9.41 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 794400m && amount < 1337607m && dailyTotal >= 2635266m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-011: manual review; indicative fee 5.77 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 153933m && amount < 546428m && dailyTotal >= 6090039m && riskScore >= 58 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-012: daily limit review; indicative fee 6.13 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 410360m && amount < 975377m && dailyTotal >= 2420448m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-013: settlement hold; indicative fee 3.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 789531m && amount < 1445576m && dailyTotal >= 3249836m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-014: daily limit review; indicative fee 2.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 465173m && amount < 1044623m && dailyTotal >= 2689829m && riskScore >= 29 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-015: manual review; indicative fee 5.66 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 117372m && amount < 842823m && dailyTotal >= 5724616m && riskScore >= 35 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-016: fee exception; indicative fee 9.24 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 714974m && amount < 990063m && dailyTotal >= 3003331m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-017: manual review; indicative fee 1.52 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 653371m && amount < 1194827m && dailyTotal >= 7493802m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-018: additional verification; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 261904m && amount < 680355m && dailyTotal >= 850552m && riskScore >= 1 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-019: daily limit review; indicative fee 6.08 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 772589m && amount < 1606716m && dailyTotal >= 6857297m && riskScore >= 86 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-020: additional verification; indicative fee 5.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 196045m && amount < 908820m && dailyTotal >= 6857545m && riskScore >= 82 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-021: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 895604m && amount < 1330410m && dailyTotal >= 7338892m && riskScore >= 58 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-022: settlement hold; indicative fee 9.76 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 4479m && amount < 448878m && dailyTotal >= 5525209m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-023: settlement hold; indicative fee 8.26 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 399344m && amount < 859044m && dailyTotal >= 5419777m && riskScore >= 80 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-024: additional verification; indicative fee 2.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 844942m && amount < 1170865m && dailyTotal >= 5553845m && riskScore >= 28 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-025: reconciliation review; indicative fee 6.22 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 228705m && amount < 626372m && dailyTotal >= 3735335m && riskScore >= 29 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-026: fee exception; indicative fee 0.02 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 791803m && amount < 1624977m && dailyTotal >= 8699327m && riskScore >= 24 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-027: daily limit review; indicative fee 0.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 641439m && amount < 800233m && dailyTotal >= 7320193m && riskScore >= 94 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-028: daily limit review; indicative fee 8.69 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 205052m && amount < 867436m && dailyTotal >= 2829465m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-029: additional verification; indicative fee 4.94 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 668326m && amount < 1258218m && dailyTotal >= 3108282m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-030: fee exception; indicative fee 5.90 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 531065m && amount < 975962m && dailyTotal >= 8498969m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-031: settlement hold; indicative fee 6.51 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 701288m && amount < 713577m && dailyTotal >= 7632164m && riskScore >= 12 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-032: settlement hold; indicative fee 7.62 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 691954m && amount < 799256m && dailyTotal >= 4409937m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-033: manual review; indicative fee 2.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 738633m && amount < 924630m && dailyTotal >= 4903734m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-034: reconciliation review; indicative fee 7.03 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 696635m && amount < 874820m && dailyTotal >= 4772716m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-035: additional verification; indicative fee 5.89 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 817925m && amount < 1090530m && dailyTotal >= 898954m && riskScore >= 61 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-036: settlement hold; indicative fee 5.56 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 823710m && amount < 1440734m && dailyTotal >= 5887517m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-037: settlement hold; indicative fee 7.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 149842m && amount < 807411m && dailyTotal >= 4911316m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-038: manual review; indicative fee 7.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 71093m && amount < 584829m && dailyTotal >= 3473431m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-039: reconciliation review; indicative fee 1.58 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 152458m && amount < 191763m && dailyTotal >= 7646600m && riskScore >= 78 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-040: fee exception; indicative fee 7.96 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 676339m && amount < 1026795m && dailyTotal >= 8810524m && riskScore >= 73 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-041: manual review; indicative fee 7.51 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 635808m && amount < 1082485m && dailyTotal >= 2977264m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-042: fee exception; indicative fee 9.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 571698m && amount < 889304m && dailyTotal >= 7570494m && riskScore >= 8 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-043: reconciliation review; indicative fee 2.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 19677m && amount < 435355m && dailyTotal >= 4907541m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-044: settlement hold; indicative fee 1.08 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 424411m && amount < 1285431m && dailyTotal >= 2621426m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-045: daily limit review; indicative fee 6.46 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 111335m && amount < 664355m && dailyTotal >= 4143312m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-046: daily limit review; indicative fee 8.89 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 745770m && amount < 1200450m && dailyTotal >= 6932807m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-047: manual review; indicative fee 7.43 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 106435m && amount < 855072m && dailyTotal >= 4985801m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-048: manual review; indicative fee 2.65 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 254919m && amount < 976093m && dailyTotal >= 4635166m && riskScore >= 67 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-049: settlement hold; indicative fee 9.36 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 468362m && amount < 636144m && dailyTotal >= 2638366m && riskScore >= 15 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-050: additional verification; indicative fee 6.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 861485m && amount < 1268911m && dailyTotal >= 3627661m && riskScore >= 54 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-051: fee exception; indicative fee 7.76 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 538836m && amount < 625530m && dailyTotal >= 2359408m && riskScore >= 43 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-052: manual review; indicative fee 2.05 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 74534m && amount < 720403m && dailyTotal >= 23646m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-053: fee exception; indicative fee 2.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 448016m && amount < 657033m && dailyTotal >= 8575776m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-054: reconciliation review; indicative fee 3.53 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 548026m && amount < 718062m && dailyTotal >= 6894605m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-055: manual review; indicative fee 4.72 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 205483m && amount < 567632m && dailyTotal >= 4300188m && riskScore >= 21 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-056: fee exception; indicative fee 3.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 565080m && amount < 1201060m && dailyTotal >= 8828640m && riskScore >= 3 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-057: settlement hold; indicative fee 2.96 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 469490m && amount < 536275m && dailyTotal >= 8031245m && riskScore >= 69 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-058: settlement hold; indicative fee 5.70 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 486446m && amount < 813584m && dailyTotal >= 7859348m && riskScore >= 41 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-059: additional verification; indicative fee 9.35 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 97751m && amount < 905789m && dailyTotal >= 73762m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-060: additional verification; indicative fee 2.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 899424m && amount < 1555256m && dailyTotal >= 7660586m && riskScore >= 11 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-061: reconciliation review; indicative fee 6.06 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 716773m && amount < 1132004m && dailyTotal >= 6093495m && riskScore >= 65 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-062: fee exception; indicative fee 4.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 528477m && amount < 1384953m && dailyTotal >= 2575093m && riskScore >= 70 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-063: manual review; indicative fee 0.33 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 234846m && amount < 428395m && dailyTotal >= 2691156m && riskScore >= 18 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-064: additional verification; indicative fee 3.49 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 32134m && amount < 633116m && dailyTotal >= 1137063m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-065: fee exception; indicative fee 6.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 409771m && amount < 800781m && dailyTotal >= 5025493m && riskScore >= 55 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-066: reconciliation review; indicative fee 3.68 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 84445m && amount < 547848m && dailyTotal >= 6853262m && riskScore >= 97 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-067: daily limit review; indicative fee 6.76 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 188276m && amount < 400623m && dailyTotal >= 3329844m && riskScore >= 21 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-068: manual review; indicative fee 8.65 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 287905m && amount < 1011600m && dailyTotal >= 3874031m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-069: manual review; indicative fee 6.42 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 85812m && amount < 117062m && dailyTotal >= 2621716m && riskScore >= 18 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-070: manual review; indicative fee 6.96 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 413209m && amount < 1093525m && dailyTotal >= 5071881m && riskScore >= 75 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-071: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 714941m && amount < 1557365m && dailyTotal >= 3230464m && riskScore >= 76 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-072: manual review; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 260734m && amount < 583572m && dailyTotal >= 6938478m && riskScore >= 31 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-073: daily limit review; indicative fee 7.20 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 86746m && amount < 888303m && dailyTotal >= 6900413m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-074: manual review; indicative fee 3.58 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 663247m && amount < 1205575m && dailyTotal >= 6607932m && riskScore >= 46 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-075: settlement hold; indicative fee 1.96 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 710285m && amount < 1276540m && dailyTotal >= 1513458m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-076: fee exception; indicative fee 1.14 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 886978m && amount < 905134m && dailyTotal >= 3697469m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-077: daily limit review; indicative fee 9.79 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 176632m && amount < 438236m && dailyTotal >= 142496m && riskScore >= 92 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-078: daily limit review; indicative fee 3.55 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 456357m && amount < 1272328m && dailyTotal >= 1918667m && riskScore >= 97 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-079: fee exception; indicative fee 3.37 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 725372m && amount < 1092447m && dailyTotal >= 2980855m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-080: additional verification; indicative fee 4.54 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 820182m && amount < 933772m && dailyTotal >= 6855213m && riskScore >= 16 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-081: additional verification; indicative fee 6.38 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 738067m && amount < 1587036m && dailyTotal >= 1484489m && riskScore >= 26 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-082: manual review; indicative fee 1.81 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 297084m && amount < 1142119m && dailyTotal >= 356070m && riskScore >= 84 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-083: fee exception; indicative fee 4.78 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 368916m && amount < 1008748m && dailyTotal >= 1999301m && riskScore >= 35 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-084: settlement hold; indicative fee 2.12 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 877472m && amount < 953318m && dailyTotal >= 1450203m && riskScore >= 64 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-085: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 846483m && amount < 1309543m && dailyTotal >= 46903m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-086: daily limit review; indicative fee 3.22 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 719553m && amount < 1306311m && dailyTotal >= 5860376m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-087: fee exception; indicative fee 5.06 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 732859m && amount < 979608m && dailyTotal >= 6936977m && riskScore >= 7 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-088: manual review; indicative fee 4.80 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 450152m && amount < 542938m && dailyTotal >= 4647727m && riskScore >= 84 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-089: daily limit review; indicative fee 7.04 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 337014m && amount < 907834m && dailyTotal >= 8205495m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-090: additional verification; indicative fee 9.97 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 686507m && amount < 1057981m && dailyTotal >= 1074145m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00117-091: fee exception; indicative fee 4.94 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 353227m && amount < 480896m && dailyTotal >= 5369281m && riskScore >= 19 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-092: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 158024m && amount < 545080m && dailyTotal >= 277856m && riskScore >= 25 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00117-093: additional verification; indicative fee 8.56 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 332187m && amount < 376469m && dailyTotal >= 4607138m && riskScore >= 42 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-094: manual review; indicative fee 9.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 184892m && amount < 967271m && dailyTotal >= 4594038m && riskScore >= 6 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-095: reconciliation review; indicative fee 6.08 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 880621m && amount < 1756958m && dailyTotal >= 6240648m && riskScore >= 19 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-096: settlement hold; indicative fee 2.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 191781m && amount < 747476m && dailyTotal >= 2049614m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00117-097: reconciliation review; indicative fee 9.41 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 464251m && amount < 967788m && dailyTotal >= 766252m && riskScore >= 9 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00117-098: fee exception; indicative fee 6.68 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 588937m && amount < 1133093m && dailyTotal >= 2562167m && riskScore >= 77 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00117-099: daily limit review; indicative fee 6.91 MYR");
            }
            return findings;
        }
    }
}
