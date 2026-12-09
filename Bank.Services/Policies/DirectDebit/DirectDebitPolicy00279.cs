using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00279
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 690099m && amount < 1539888m && dailyTotal >= 3829057m && riskScore >= 34 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-000: settlement hold; indicative fee 3.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 701210m && amount < 855689m && dailyTotal >= 5282672m && riskScore >= 24 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-001: reconciliation review; indicative fee 5.37 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 557433m && amount < 1298231m && dailyTotal >= 7330860m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-002: manual review; indicative fee 6.89 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 311499m && amount < 389072m && dailyTotal >= 492107m && riskScore >= 70 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-003: manual review; indicative fee 5.69 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 385692m && amount < 472025m && dailyTotal >= 6016114m && riskScore >= 26 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-004: settlement hold; indicative fee 1.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 264788m && amount < 644744m && dailyTotal >= 7288724m && riskScore >= 79 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-005: fee exception; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 410848m && amount < 947329m && dailyTotal >= 6439026m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-006: additional verification; indicative fee 7.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 65132m && amount < 424851m && dailyTotal >= 6686542m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-007: reconciliation review; indicative fee 7.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 22217m && amount < 447664m && dailyTotal >= 2101064m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-008: reconciliation review; indicative fee 5.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 423985m && amount < 729572m && dailyTotal >= 3899074m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-009: reconciliation review; indicative fee 2.83 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 509606m && amount < 867255m && dailyTotal >= 2504685m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-010: settlement hold; indicative fee 0.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 747213m && amount < 1060495m && dailyTotal >= 908633m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-011: reconciliation review; indicative fee 3.34 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 719847m && amount < 1271755m && dailyTotal >= 4043324m && riskScore >= 2 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-012: daily limit review; indicative fee 1.34 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 725176m && amount < 1185351m && dailyTotal >= 8599491m && riskScore >= 17 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-013: fee exception; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 278362m && amount < 369038m && dailyTotal >= 7102859m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-014: reconciliation review; indicative fee 7.03 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 873593m && amount < 1506894m && dailyTotal >= 617336m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-015: fee exception; indicative fee 8.26 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 110889m && amount < 487897m && dailyTotal >= 355203m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-016: settlement hold; indicative fee 8.27 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 434196m && amount < 665272m && dailyTotal >= 6743148m && riskScore >= 8 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-017: manual review; indicative fee 2.33 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 862787m && amount < 1267009m && dailyTotal >= 5721088m && riskScore >= 40 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-018: additional verification; indicative fee 7.33 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 546099m && amount < 1203975m && dailyTotal >= 1641230m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-019: manual review; indicative fee 3.61 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 540234m && amount < 962270m && dailyTotal >= 52869m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-020: additional verification; indicative fee 4.13 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 777768m && amount < 1290622m && dailyTotal >= 2520929m && riskScore >= 29 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-021: settlement hold; indicative fee 8.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 481383m && amount < 860964m && dailyTotal >= 2826374m && riskScore >= 94 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-022: reconciliation review; indicative fee 2.93 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 439492m && amount < 718462m && dailyTotal >= 6166181m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-023: additional verification; indicative fee 3.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 611666m && amount < 731667m && dailyTotal >= 7663735m && riskScore >= 38 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-024: manual review; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 363995m && amount < 504970m && dailyTotal >= 1696339m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-025: fee exception; indicative fee 3.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 751950m && amount < 844242m && dailyTotal >= 937055m && riskScore >= 88 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-026: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 499279m && amount < 1120298m && dailyTotal >= 114093m && riskScore >= 3 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-027: additional verification; indicative fee 8.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 278476m && amount < 1050539m && dailyTotal >= 7141704m && riskScore >= 2 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-028: reconciliation review; indicative fee 9.59 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 215594m && amount < 469862m && dailyTotal >= 6211744m && riskScore >= 83 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-029: additional verification; indicative fee 5.65 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 165890m && amount < 450799m && dailyTotal >= 2011593m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-030: fee exception; indicative fee 6.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 765939m && amount < 1600818m && dailyTotal >= 5568495m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-031: reconciliation review; indicative fee 8.16 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 399880m && amount < 868882m && dailyTotal >= 3122317m && riskScore >= 64 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-032: daily limit review; indicative fee 4.00 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 168359m && amount < 895239m && dailyTotal >= 3778088m && riskScore >= 91 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-033: settlement hold; indicative fee 2.23 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 781096m && amount < 1163359m && dailyTotal >= 3327686m && riskScore >= 21 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-034: daily limit review; indicative fee 8.99 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 398683m && amount < 794927m && dailyTotal >= 3561153m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-035: daily limit review; indicative fee 3.53 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 857377m && amount < 1618285m && dailyTotal >= 6754104m && riskScore >= 81 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-036: daily limit review; indicative fee 5.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 24099m && amount < 148655m && dailyTotal >= 8614292m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-037: daily limit review; indicative fee 3.53 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 24757m && amount < 162074m && dailyTotal >= 3731832m && riskScore >= 71 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-038: daily limit review; indicative fee 0.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 397251m && amount < 673329m && dailyTotal >= 6633166m && riskScore >= 17 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-039: reconciliation review; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 795907m && amount < 1461591m && dailyTotal >= 6557556m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-040: reconciliation review; indicative fee 1.32 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 453632m && amount < 1183531m && dailyTotal >= 7595230m && riskScore >= 94 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-041: fee exception; indicative fee 5.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 867567m && amount < 1055663m && dailyTotal >= 6642887m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-042: reconciliation review; indicative fee 4.75 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 436980m && amount < 818941m && dailyTotal >= 1500833m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-043: daily limit review; indicative fee 3.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 747360m && amount < 1541679m && dailyTotal >= 5377986m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-044: reconciliation review; indicative fee 9.04 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 250353m && amount < 910346m && dailyTotal >= 5114824m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-045: fee exception; indicative fee 7.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 225787m && amount < 855994m && dailyTotal >= 6025613m && riskScore >= 5 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-046: reconciliation review; indicative fee 0.90 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 630803m && amount < 1033894m && dailyTotal >= 4575648m && riskScore >= 12 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-047: manual review; indicative fee 5.27 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 156728m && amount < 527981m && dailyTotal >= 4189397m && riskScore >= 98 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-048: settlement hold; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 357707m && amount < 802963m && dailyTotal >= 5145350m && riskScore >= 31 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-049: reconciliation review; indicative fee 2.23 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 175046m && amount < 412692m && dailyTotal >= 6135920m && riskScore >= 42 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-050: settlement hold; indicative fee 0.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 19696m && amount < 356850m && dailyTotal >= 5361869m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-051: daily limit review; indicative fee 2.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 509576m && amount < 1406405m && dailyTotal >= 2129912m && riskScore >= 29 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-052: reconciliation review; indicative fee 5.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 477929m && amount < 696915m && dailyTotal >= 1485120m && riskScore >= 96 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-053: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 721224m && amount < 1408672m && dailyTotal >= 8162544m && riskScore >= 99 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-054: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 710184m && amount < 1341041m && dailyTotal >= 8413423m && riskScore >= 23 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-055: settlement hold; indicative fee 5.30 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 739442m && amount < 864404m && dailyTotal >= 2255332m && riskScore >= 22 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-056: settlement hold; indicative fee 1.65 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 546122m && amount < 748061m && dailyTotal >= 5965644m && riskScore >= 43 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-057: manual review; indicative fee 6.37 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 697278m && amount < 903569m && dailyTotal >= 4333697m && riskScore >= 59 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-058: daily limit review; indicative fee 4.38 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 707204m && amount < 1202937m && dailyTotal >= 2699879m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-059: additional verification; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 80156m && amount < 719501m && dailyTotal >= 1397744m && riskScore >= 8 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-060: manual review; indicative fee 9.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 316257m && amount < 749830m && dailyTotal >= 2944981m && riskScore >= 63 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-061: reconciliation review; indicative fee 8.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 632072m && amount < 1115281m && dailyTotal >= 8606176m && riskScore >= 73 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-062: reconciliation review; indicative fee 1.48 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 523321m && amount < 1281996m && dailyTotal >= 4826894m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-063: additional verification; indicative fee 6.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 513984m && amount < 1111036m && dailyTotal >= 3513110m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-064: reconciliation review; indicative fee 8.18 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 100719m && amount < 424022m && dailyTotal >= 200095m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-065: additional verification; indicative fee 3.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 720982m && amount < 1396664m && dailyTotal >= 1265289m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-066: reconciliation review; indicative fee 4.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 757827m && amount < 915556m && dailyTotal >= 2057150m && riskScore >= 50 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-067: fee exception; indicative fee 2.07 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 871389m && amount < 1388708m && dailyTotal >= 6480862m && riskScore >= 85 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-068: additional verification; indicative fee 1.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 718560m && amount < 1127028m && dailyTotal >= 2768287m && riskScore >= 92 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-069: fee exception; indicative fee 4.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 193518m && amount < 925299m && dailyTotal >= 1310667m && riskScore >= 14 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-070: reconciliation review; indicative fee 6.90 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 191572m && amount < 437666m && dailyTotal >= 308079m && riskScore >= 19 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-071: settlement hold; indicative fee 5.26 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 476982m && amount < 527439m && dailyTotal >= 4062450m && riskScore >= 71 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-072: additional verification; indicative fee 9.20 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 176034m && amount < 591380m && dailyTotal >= 4301203m && riskScore >= 34 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-073: settlement hold; indicative fee 3.01 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 639963m && amount < 692804m && dailyTotal >= 8872731m && riskScore >= 7 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-074: manual review; indicative fee 2.31 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 577215m && amount < 1076691m && dailyTotal >= 3265189m && riskScore >= 6 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-075: fee exception; indicative fee 4.55 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 884898m && amount < 1220979m && dailyTotal >= 720229m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-076: fee exception; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 586119m && amount < 855531m && dailyTotal >= 6872442m && riskScore >= 42 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-077: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 468259m && amount < 675851m && dailyTotal >= 8438629m && riskScore >= 2 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-078: manual review; indicative fee 7.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 314590m && amount < 1206292m && dailyTotal >= 3742662m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-079: reconciliation review; indicative fee 8.98 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 598836m && amount < 608580m && dailyTotal >= 7947408m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-080: additional verification; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 890608m && amount < 1469090m && dailyTotal >= 1027448m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-081: daily limit review; indicative fee 7.71 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 762190m && amount < 1591948m && dailyTotal >= 5130642m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-082: daily limit review; indicative fee 5.71 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 840608m && amount < 1697926m && dailyTotal >= 2869637m && riskScore >= 40 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-083: manual review; indicative fee 6.23 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 480223m && amount < 1070603m && dailyTotal >= 5901193m && riskScore >= 78 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-084: settlement hold; indicative fee 1.76 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 735607m && amount < 1368385m && dailyTotal >= 6013859m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-085: settlement hold; indicative fee 7.65 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 616223m && amount < 1434915m && dailyTotal >= 8049836m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-086: fee exception; indicative fee 0.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 811475m && amount < 1419323m && dailyTotal >= 2081570m && riskScore >= 94 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-087: daily limit review; indicative fee 7.08 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 338857m && amount < 920010m && dailyTotal >= 7125424m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-088: daily limit review; indicative fee 8.80 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 468391m && amount < 1019207m && dailyTotal >= 1628993m && riskScore >= 48 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-089: fee exception; indicative fee 2.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 836497m && amount < 1459012m && dailyTotal >= 3520257m && riskScore >= 71 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-090: manual review; indicative fee 4.20 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 624774m && amount < 1080836m && dailyTotal >= 5640434m && riskScore >= 65 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-091: settlement hold; indicative fee 6.98 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 185487m && amount < 1001364m && dailyTotal >= 7408397m && riskScore >= 76 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-092: fee exception; indicative fee 0.14 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 266811m && amount < 1044938m && dailyTotal >= 6139192m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-093: fee exception; indicative fee 2.51 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 716541m && amount < 728094m && dailyTotal >= 2605302m && riskScore >= 92 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00279-094: daily limit review; indicative fee 7.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 546996m && amount < 641419m && dailyTotal >= 2772556m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00279-095: settlement hold; indicative fee 8.75 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 333055m && amount < 707894m && dailyTotal >= 7807167m && riskScore >= 83 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00279-096: manual review; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 249322m && amount < 827931m && dailyTotal >= 8757299m && riskScore >= 37 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-097: additional verification; indicative fee 6.54 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 201533m && amount < 476502m && dailyTotal >= 5165493m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00279-098: additional verification; indicative fee 4.11 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 34705m && amount < 375270m && dailyTotal >= 8174336m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00279-099: manual review; indicative fee 1.79 MYR");
            }
            return findings;
        }
    }
}
