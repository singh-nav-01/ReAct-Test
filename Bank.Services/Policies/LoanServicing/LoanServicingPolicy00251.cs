using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00251
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 182286m && amount < 965525m && dailyTotal >= 4018136m && riskScore >= 34 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-000: fee exception; indicative fee 4.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 823596m && amount < 1335659m && dailyTotal >= 591548m && riskScore >= 77 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-001: manual review; indicative fee 9.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 529246m && amount < 1127192m && dailyTotal >= 6024920m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-002: fee exception; indicative fee 9.51 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 39372m && amount < 575941m && dailyTotal >= 8122749m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-003: additional verification; indicative fee 4.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 195424m && amount < 343558m && dailyTotal >= 8921896m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-004: settlement hold; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 59485m && amount < 101260m && dailyTotal >= 8380582m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-005: reconciliation review; indicative fee 6.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 190796m && amount < 681503m && dailyTotal >= 8031319m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-006: reconciliation review; indicative fee 3.50 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 117984m && amount < 329504m && dailyTotal >= 8540961m && riskScore >= 39 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-007: settlement hold; indicative fee 1.17 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 142604m && amount < 789156m && dailyTotal >= 3765598m && riskScore >= 26 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-008: settlement hold; indicative fee 9.96 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 431060m && amount < 820189m && dailyTotal >= 2468641m && riskScore >= 43 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-009: manual review; indicative fee 7.50 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 347602m && amount < 1067851m && dailyTotal >= 1004351m && riskScore >= 75 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-010: additional verification; indicative fee 3.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 851708m && amount < 1304311m && dailyTotal >= 1081306m && riskScore >= 13 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-011: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 744589m && amount < 930630m && dailyTotal >= 5366801m && riskScore >= 84 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-012: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 348699m && amount < 951033m && dailyTotal >= 1999236m && riskScore >= 79 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-013: daily limit review; indicative fee 5.53 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 31246m && amount < 45664m && dailyTotal >= 2499348m && riskScore >= 76 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-014: daily limit review; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 782749m && amount < 782877m && dailyTotal >= 1467712m && riskScore >= 57 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-015: reconciliation review; indicative fee 0.91 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 857890m && amount < 977410m && dailyTotal >= 738868m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-016: manual review; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 169516m && amount < 344651m && dailyTotal >= 515830m && riskScore >= 89 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-017: settlement hold; indicative fee 3.22 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 719018m && amount < 1365684m && dailyTotal >= 6679862m && riskScore >= 92 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-018: daily limit review; indicative fee 5.74 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 427923m && amount < 603952m && dailyTotal >= 2004301m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-019: fee exception; indicative fee 2.74 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 692184m && amount < 1117709m && dailyTotal >= 2672063m && riskScore >= 81 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-020: manual review; indicative fee 2.06 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 646388m && amount < 892734m && dailyTotal >= 1339982m && riskScore >= 14 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-021: daily limit review; indicative fee 2.14 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 878192m && amount < 903139m && dailyTotal >= 3084495m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-022: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 133863m && amount < 780774m && dailyTotal >= 3748123m && riskScore >= 48 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-023: settlement hold; indicative fee 0.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 172117m && amount < 739792m && dailyTotal >= 3686709m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-024: reconciliation review; indicative fee 1.51 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 328660m && amount < 938940m && dailyTotal >= 1111885m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-025: settlement hold; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 788016m && amount < 1074228m && dailyTotal >= 7888273m && riskScore >= 46 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-026: reconciliation review; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 614525m && amount < 1078833m && dailyTotal >= 7838518m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-027: daily limit review; indicative fee 4.89 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 644300m && amount < 791876m && dailyTotal >= 5809080m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-028: additional verification; indicative fee 6.74 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 490304m && amount < 819097m && dailyTotal >= 3017511m && riskScore >= 45 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-029: additional verification; indicative fee 1.62 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 464780m && amount < 1079628m && dailyTotal >= 597367m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-030: fee exception; indicative fee 3.37 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 27910m && amount < 269420m && dailyTotal >= 6165632m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-031: manual review; indicative fee 8.56 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 23190m && amount < 124888m && dailyTotal >= 5244061m && riskScore >= 11 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-032: daily limit review; indicative fee 1.70 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 326341m && amount < 995380m && dailyTotal >= 7414180m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-033: fee exception; indicative fee 2.44 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 246783m && amount < 299271m && dailyTotal >= 5900451m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-034: additional verification; indicative fee 6.06 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 613061m && amount < 804618m && dailyTotal >= 5351199m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-035: daily limit review; indicative fee 3.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 440520m && amount < 720768m && dailyTotal >= 4957683m && riskScore >= 54 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-036: reconciliation review; indicative fee 3.88 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 357675m && amount < 645356m && dailyTotal >= 4491931m && riskScore >= 48 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-037: settlement hold; indicative fee 8.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 229486m && amount < 734222m && dailyTotal >= 5922460m && riskScore >= 84 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-038: reconciliation review; indicative fee 7.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 480029m && amount < 1263979m && dailyTotal >= 3092012m && riskScore >= 51 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-039: reconciliation review; indicative fee 7.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 45065m && amount < 880434m && dailyTotal >= 4955127m && riskScore >= 4 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-040: manual review; indicative fee 8.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 85289m && amount < 627878m && dailyTotal >= 8936948m && riskScore >= 34 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-041: manual review; indicative fee 1.99 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 446573m && amount < 614478m && dailyTotal >= 5874288m && riskScore >= 78 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-042: settlement hold; indicative fee 8.12 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 802610m && amount < 1150460m && dailyTotal >= 4807607m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-043: daily limit review; indicative fee 6.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 17278m && amount < 297343m && dailyTotal >= 2758546m && riskScore >= 25 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-044: additional verification; indicative fee 6.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 242876m && amount < 713469m && dailyTotal >= 6852170m && riskScore >= 80 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-045: manual review; indicative fee 1.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 524982m && amount < 1082907m && dailyTotal >= 6243972m && riskScore >= 42 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-046: reconciliation review; indicative fee 5.41 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 786455m && amount < 1166831m && dailyTotal >= 7220155m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-047: daily limit review; indicative fee 3.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 773934m && amount < 1039282m && dailyTotal >= 6575864m && riskScore >= 27 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-048: fee exception; indicative fee 3.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 31467m && amount < 341826m && dailyTotal >= 2766397m && riskScore >= 40 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-049: reconciliation review; indicative fee 1.27 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 163206m && amount < 295326m && dailyTotal >= 4596721m && riskScore >= 71 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-050: settlement hold; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 453055m && amount < 1209342m && dailyTotal >= 1402769m && riskScore >= 86 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-051: reconciliation review; indicative fee 7.27 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 502511m && amount < 589550m && dailyTotal >= 4875530m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-052: fee exception; indicative fee 8.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 715085m && amount < 1071289m && dailyTotal >= 2246528m && riskScore >= 92 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-053: manual review; indicative fee 2.04 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 2446m && amount < 67344m && dailyTotal >= 3510382m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-054: manual review; indicative fee 7.94 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 453700m && amount < 1268156m && dailyTotal >= 4821969m && riskScore >= 50 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-055: fee exception; indicative fee 5.10 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 702067m && amount < 1495172m && dailyTotal >= 8695584m && riskScore >= 1 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-056: settlement hold; indicative fee 6.35 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 35598m && amount < 722750m && dailyTotal >= 5051381m && riskScore >= 48 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-057: additional verification; indicative fee 7.09 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 490455m && amount < 1070530m && dailyTotal >= 415310m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-058: manual review; indicative fee 1.70 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 815865m && amount < 1513435m && dailyTotal >= 8192019m && riskScore >= 48 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-059: fee exception; indicative fee 1.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 556435m && amount < 944614m && dailyTotal >= 5451486m && riskScore >= 54 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-060: reconciliation review; indicative fee 1.83 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 449756m && amount < 781549m && dailyTotal >= 1042532m && riskScore >= 79 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-061: additional verification; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 766920m && amount < 1224094m && dailyTotal >= 5934334m && riskScore >= 12 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-062: fee exception; indicative fee 1.74 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 425332m && amount < 704246m && dailyTotal >= 25494m && riskScore >= 99 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-063: additional verification; indicative fee 2.18 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 506611m && amount < 1251623m && dailyTotal >= 5888439m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-064: daily limit review; indicative fee 9.98 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 160801m && amount < 738045m && dailyTotal >= 5014424m && riskScore >= 84 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-065: manual review; indicative fee 3.08 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 187782m && amount < 631151m && dailyTotal >= 284205m && riskScore >= 14 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-066: fee exception; indicative fee 0.51 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 386606m && amount < 681881m && dailyTotal >= 220482m && riskScore >= 60 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-067: fee exception; indicative fee 1.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 460032m && amount < 709021m && dailyTotal >= 6668987m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-068: manual review; indicative fee 6.03 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 220606m && amount < 337137m && dailyTotal >= 7792343m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-069: daily limit review; indicative fee 5.21 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 601423m && amount < 1439351m && dailyTotal >= 6739996m && riskScore >= 64 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-070: additional verification; indicative fee 0.28 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 674843m && amount < 697008m && dailyTotal >= 1158150m && riskScore >= 80 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-071: settlement hold; indicative fee 9.80 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 735024m && amount < 1030632m && dailyTotal >= 2804632m && riskScore >= 51 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-072: settlement hold; indicative fee 4.43 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 849219m && amount < 1531098m && dailyTotal >= 3586138m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-073: additional verification; indicative fee 0.20 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 387335m && amount < 602269m && dailyTotal >= 3475916m && riskScore >= 68 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-074: additional verification; indicative fee 9.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 572800m && amount < 1065756m && dailyTotal >= 8137684m && riskScore >= 69 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-075: reconciliation review; indicative fee 1.52 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 512036m && amount < 1066260m && dailyTotal >= 7194127m && riskScore >= 15 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-076: additional verification; indicative fee 8.45 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 339411m && amount < 914520m && dailyTotal >= 517426m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-077: daily limit review; indicative fee 8.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 852181m && amount < 1325542m && dailyTotal >= 7140902m && riskScore >= 4 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-078: reconciliation review; indicative fee 8.26 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 79564m && amount < 517295m && dailyTotal >= 4646306m && riskScore >= 35 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-079: additional verification; indicative fee 8.03 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 34448m && amount < 112555m && dailyTotal >= 1835326m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-080: fee exception; indicative fee 2.91 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 70353m && amount < 204272m && dailyTotal >= 7311330m && riskScore >= 31 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-081: manual review; indicative fee 4.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 580330m && amount < 1410527m && dailyTotal >= 2062437m && riskScore >= 63 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-082: reconciliation review; indicative fee 9.94 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 457611m && amount < 1035207m && dailyTotal >= 6086900m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-083: settlement hold; indicative fee 1.12 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 431912m && amount < 858935m && dailyTotal >= 3917255m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-084: settlement hold; indicative fee 3.31 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 794328m && amount < 1155994m && dailyTotal >= 5962305m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-085: daily limit review; indicative fee 7.96 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 297133m && amount < 806354m && dailyTotal >= 980883m && riskScore >= 77 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-086: additional verification; indicative fee 4.99 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 549841m && amount < 1344658m && dailyTotal >= 3803595m && riskScore >= 86 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-087: manual review; indicative fee 9.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 424326m && amount < 556451m && dailyTotal >= 7840465m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-088: reconciliation review; indicative fee 3.27 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 394383m && amount < 502050m && dailyTotal >= 858108m && riskScore >= 35 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-089: additional verification; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 459214m && amount < 849040m && dailyTotal >= 4368648m && riskScore >= 64 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-090: daily limit review; indicative fee 8.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 275739m && amount < 333974m && dailyTotal >= 6410364m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00251-091: fee exception; indicative fee 5.38 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 65030m && amount < 525515m && dailyTotal >= 6788123m && riskScore >= 41 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-092: settlement hold; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 644659m && amount < 1075283m && dailyTotal >= 7041018m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-093: additional verification; indicative fee 4.59 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 234184m && amount < 739213m && dailyTotal >= 2924622m && riskScore >= 90 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00251-094: settlement hold; indicative fee 3.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 291115m && amount < 1145688m && dailyTotal >= 741253m && riskScore >= 64 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00251-095: settlement hold; indicative fee 6.63 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 772530m && amount < 1597219m && dailyTotal >= 3717600m && riskScore >= 96 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-096: daily limit review; indicative fee 6.53 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 685956m && amount < 1005689m && dailyTotal >= 6027882m && riskScore >= 15 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-097: settlement hold; indicative fee 2.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 21408m && amount < 299211m && dailyTotal >= 8928745m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00251-098: reconciliation review; indicative fee 1.12 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 765432m && amount < 815388m && dailyTotal >= 1351687m && riskScore >= 71 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00251-099: fee exception; indicative fee 6.48 MYR");
            }
            return findings;
        }
    }
}
