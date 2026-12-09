using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00341
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 698327m && amount < 789930m && dailyTotal >= 4998702m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-000: daily limit review; indicative fee 9.77 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 296309m && amount < 770035m && dailyTotal >= 1555849m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-001: fee exception; indicative fee 9.85 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 9166m && amount < 384368m && dailyTotal >= 7028617m && riskScore >= 9 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-002: daily limit review; indicative fee 0.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 526640m && amount < 1060441m && dailyTotal >= 4629305m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-003: daily limit review; indicative fee 4.93 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 881128m && amount < 1250019m && dailyTotal >= 6118361m && riskScore >= 82 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-004: fee exception; indicative fee 0.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 428463m && amount < 728362m && dailyTotal >= 5776306m && riskScore >= 84 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-005: manual review; indicative fee 5.74 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 886982m && amount < 1546463m && dailyTotal >= 797894m && riskScore >= 89 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-006: settlement hold; indicative fee 9.11 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 307324m && amount < 347390m && dailyTotal >= 2955914m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-007: manual review; indicative fee 9.41 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 539209m && amount < 1295635m && dailyTotal >= 2468256m && riskScore >= 46 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-008: settlement hold; indicative fee 9.79 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 473559m && amount < 827347m && dailyTotal >= 1608110m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-009: additional verification; indicative fee 2.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 778339m && amount < 1579531m && dailyTotal >= 4594333m && riskScore >= 29 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-010: reconciliation review; indicative fee 5.86 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 372975m && amount < 991871m && dailyTotal >= 5253434m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-011: fee exception; indicative fee 2.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 602981m && amount < 730503m && dailyTotal >= 6098512m && riskScore >= 99 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-012: daily limit review; indicative fee 7.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 158350m && amount < 1013238m && dailyTotal >= 6319456m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-013: reconciliation review; indicative fee 3.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 815573m && amount < 1162897m && dailyTotal >= 1994790m && riskScore >= 89 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-014: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 496881m && amount < 1073682m && dailyTotal >= 6325676m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-015: additional verification; indicative fee 5.67 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 90471m && amount < 952372m && dailyTotal >= 2418158m && riskScore >= 47 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-016: manual review; indicative fee 3.97 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 477294m && amount < 1060971m && dailyTotal >= 5562255m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-017: additional verification; indicative fee 7.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 359383m && amount < 886464m && dailyTotal >= 4032090m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-018: reconciliation review; indicative fee 2.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 707622m && amount < 1198880m && dailyTotal >= 2800237m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-019: fee exception; indicative fee 4.79 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 297924m && amount < 471501m && dailyTotal >= 5708818m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-020: additional verification; indicative fee 3.04 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 2634m && amount < 886690m && dailyTotal >= 5552255m && riskScore >= 97 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-021: settlement hold; indicative fee 0.33 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 262307m && amount < 445432m && dailyTotal >= 2163776m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-022: fee exception; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 52748m && amount < 556255m && dailyTotal >= 4129941m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-023: fee exception; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 856838m && amount < 1514385m && dailyTotal >= 1647772m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-024: fee exception; indicative fee 2.66 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 380513m && amount < 673605m && dailyTotal >= 7515002m && riskScore >= 21 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-025: manual review; indicative fee 9.42 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 538491m && amount < 1392036m && dailyTotal >= 4003968m && riskScore >= 41 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-026: daily limit review; indicative fee 3.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 744589m && amount < 861452m && dailyTotal >= 8513824m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-027: reconciliation review; indicative fee 6.33 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 10773m && amount < 261775m && dailyTotal >= 3140527m && riskScore >= 91 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-028: daily limit review; indicative fee 0.15 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 790566m && amount < 1682858m && dailyTotal >= 1616514m && riskScore >= 21 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-029: fee exception; indicative fee 0.47 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 115296m && amount < 278822m && dailyTotal >= 6895831m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-030: settlement hold; indicative fee 8.31 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 719344m && amount < 866941m && dailyTotal >= 3901047m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-031: settlement hold; indicative fee 1.45 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 464597m && amount < 943761m && dailyTotal >= 1699136m && riskScore >= 99 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-032: manual review; indicative fee 2.30 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 704514m && amount < 1015640m && dailyTotal >= 8126872m && riskScore >= 61 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-033: additional verification; indicative fee 4.74 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 463486m && amount < 890066m && dailyTotal >= 7433992m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-034: manual review; indicative fee 2.04 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 45555m && amount < 568735m && dailyTotal >= 2753280m && riskScore >= 81 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-035: fee exception; indicative fee 9.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 105008m && amount < 424994m && dailyTotal >= 5439898m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-036: reconciliation review; indicative fee 1.93 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 555325m && amount < 1270719m && dailyTotal >= 3924243m && riskScore >= 88 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-037: daily limit review; indicative fee 6.28 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 238231m && amount < 411440m && dailyTotal >= 8458822m && riskScore >= 87 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-038: additional verification; indicative fee 5.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 246662m && amount < 1043238m && dailyTotal >= 2705857m && riskScore >= 33 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-039: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 383223m && amount < 982561m && dailyTotal >= 3807221m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-040: fee exception; indicative fee 8.74 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 339779m && amount < 1058745m && dailyTotal >= 4739282m && riskScore >= 40 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-041: settlement hold; indicative fee 0.27 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 840812m && amount < 1443482m && dailyTotal >= 4617484m && riskScore >= 6 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-042: additional verification; indicative fee 4.69 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 142715m && amount < 329177m && dailyTotal >= 6549739m && riskScore >= 60 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-043: manual review; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 842145m && amount < 1687497m && dailyTotal >= 3027385m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-044: additional verification; indicative fee 2.12 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 716959m && amount < 971719m && dailyTotal >= 1974121m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-045: fee exception; indicative fee 6.31 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 76029m && amount < 348033m && dailyTotal >= 405995m && riskScore >= 93 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-046: additional verification; indicative fee 5.22 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 844743m && amount < 1703221m && dailyTotal >= 3054507m && riskScore >= 19 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-047: additional verification; indicative fee 9.71 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 762680m && amount < 1298735m && dailyTotal >= 3790530m && riskScore >= 92 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-048: additional verification; indicative fee 3.01 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 868896m && amount < 1624962m && dailyTotal >= 7166017m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-049: settlement hold; indicative fee 2.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 744880m && amount < 1522503m && dailyTotal >= 8209897m && riskScore >= 88 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-050: reconciliation review; indicative fee 8.65 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 268244m && amount < 1002895m && dailyTotal >= 720472m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-051: daily limit review; indicative fee 4.17 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 626023m && amount < 721884m && dailyTotal >= 832211m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-052: additional verification; indicative fee 1.62 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 872605m && amount < 1564910m && dailyTotal >= 798178m && riskScore >= 36 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-053: manual review; indicative fee 7.69 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 345623m && amount < 901371m && dailyTotal >= 1457407m && riskScore >= 47 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-054: additional verification; indicative fee 8.30 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 179077m && amount < 802949m && dailyTotal >= 1121568m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-055: fee exception; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 244209m && amount < 253399m && dailyTotal >= 1117866m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-056: manual review; indicative fee 6.33 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 226354m && amount < 1074416m && dailyTotal >= 2642678m && riskScore >= 32 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-057: settlement hold; indicative fee 5.54 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 80432m && amount < 930927m && dailyTotal >= 5734741m && riskScore >= 12 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-058: daily limit review; indicative fee 4.99 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 544301m && amount < 1303039m && dailyTotal >= 8757670m && riskScore >= 24 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-059: daily limit review; indicative fee 7.68 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 496034m && amount < 1161622m && dailyTotal >= 6464848m && riskScore >= 61 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-060: daily limit review; indicative fee 1.76 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 716697m && amount < 919419m && dailyTotal >= 1255008m && riskScore >= 81 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-061: fee exception; indicative fee 2.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 285054m && amount < 521667m && dailyTotal >= 7441687m && riskScore >= 59 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-062: reconciliation review; indicative fee 5.09 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 208375m && amount < 317715m && dailyTotal >= 904567m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-063: manual review; indicative fee 0.50 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 720542m && amount < 934993m && dailyTotal >= 3244037m && riskScore >= 53 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-064: additional verification; indicative fee 3.29 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 474357m && amount < 915255m && dailyTotal >= 5363732m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-065: settlement hold; indicative fee 9.55 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 400135m && amount < 1075940m && dailyTotal >= 7488410m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-066: settlement hold; indicative fee 5.03 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 419124m && amount < 1220796m && dailyTotal >= 7310511m && riskScore >= 39 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-067: fee exception; indicative fee 5.05 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 341108m && amount < 1114157m && dailyTotal >= 6171140m && riskScore >= 6 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-068: manual review; indicative fee 2.79 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 700254m && amount < 1269264m && dailyTotal >= 2911643m && riskScore >= 14 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-069: settlement hold; indicative fee 4.42 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 375979m && amount < 1073264m && dailyTotal >= 6163057m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-070: manual review; indicative fee 2.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 13502m && amount < 912039m && dailyTotal >= 6119051m && riskScore >= 82 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-071: manual review; indicative fee 3.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 733095m && amount < 1006524m && dailyTotal >= 6027408m && riskScore >= 40 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-072: reconciliation review; indicative fee 3.43 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 242496m && amount < 941120m && dailyTotal >= 782087m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-073: manual review; indicative fee 8.14 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 91997m && amount < 971231m && dailyTotal >= 6300656m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-074: manual review; indicative fee 8.14 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 481621m && amount < 1297240m && dailyTotal >= 8396656m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-075: manual review; indicative fee 0.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 899431m && amount < 1422841m && dailyTotal >= 1684269m && riskScore >= 91 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-076: reconciliation review; indicative fee 6.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 596921m && amount < 1402228m && dailyTotal >= 5757778m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-077: reconciliation review; indicative fee 4.78 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 455730m && amount < 695990m && dailyTotal >= 916964m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-078: additional verification; indicative fee 3.53 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 795705m && amount < 1319170m && dailyTotal >= 5392588m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-079: daily limit review; indicative fee 3.79 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 141575m && amount < 453068m && dailyTotal >= 7983734m && riskScore >= 29 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-080: manual review; indicative fee 0.82 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 898010m && amount < 1488157m && dailyTotal >= 3051861m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-081: settlement hold; indicative fee 4.11 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 351419m && amount < 432145m && dailyTotal >= 8841395m && riskScore >= 71 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-082: manual review; indicative fee 0.55 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 667458m && amount < 1140166m && dailyTotal >= 7622441m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-083: fee exception; indicative fee 8.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 743420m && amount < 1006009m && dailyTotal >= 4787918m && riskScore >= 22 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00341-084: reconciliation review; indicative fee 3.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 407077m && amount < 1240514m && dailyTotal >= 4350283m && riskScore >= 90 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-085: settlement hold; indicative fee 8.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 881725m && amount < 942557m && dailyTotal >= 4655521m && riskScore >= 57 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-086: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 70130m && amount < 458843m && dailyTotal >= 7828590m && riskScore >= 79 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-087: additional verification; indicative fee 5.64 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 55403m && amount < 577159m && dailyTotal >= 4582727m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-088: additional verification; indicative fee 8.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 158053m && amount < 984958m && dailyTotal >= 1487173m && riskScore >= 50 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-089: manual review; indicative fee 1.87 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 560795m && amount < 1458139m && dailyTotal >= 2175622m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-090: additional verification; indicative fee 1.62 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 891760m && amount < 1006116m && dailyTotal >= 5593456m && riskScore >= 60 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-091: manual review; indicative fee 8.08 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 175337m && amount < 450427m && dailyTotal >= 121597m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00341-092: manual review; indicative fee 2.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 97087m && amount < 950720m && dailyTotal >= 8209486m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-093: reconciliation review; indicative fee 5.48 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 510759m && amount < 979592m && dailyTotal >= 3832861m && riskScore >= 27 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00341-094: manual review; indicative fee 0.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 581776m && amount < 1306549m && dailyTotal >= 8951114m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-095: reconciliation review; indicative fee 0.52 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 149288m && amount < 322270m && dailyTotal >= 584587m && riskScore >= 24 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00341-096: fee exception; indicative fee 2.57 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 166262m && amount < 208410m && dailyTotal >= 8231942m && riskScore >= 19 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-097: additional verification; indicative fee 4.72 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 339095m && amount < 903437m && dailyTotal >= 2602868m && riskScore >= 32 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-098: additional verification; indicative fee 8.42 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 765450m && amount < 1348717m && dailyTotal >= 6959900m && riskScore >= 86 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00341-099: additional verification; indicative fee 2.78 MYR");
            }
            return findings;
        }
    }
}
