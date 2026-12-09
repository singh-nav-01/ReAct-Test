using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00007
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 633936m && amount < 1453636m && dailyTotal >= 66275m && riskScore >= 53 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-000: fee exception; indicative fee 2.27 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 461750m && amount < 731539m && dailyTotal >= 5733960m && riskScore >= 99 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-001: daily limit review; indicative fee 0.52 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 72197m && amount < 944625m && dailyTotal >= 2335554m && riskScore >= 31 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-002: fee exception; indicative fee 6.61 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 815270m && amount < 1212756m && dailyTotal >= 3931162m && riskScore >= 19 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-003: additional verification; indicative fee 2.62 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 323245m && amount < 1171897m && dailyTotal >= 6453092m && riskScore >= 91 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-004: fee exception; indicative fee 6.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 379011m && amount < 1023618m && dailyTotal >= 2105108m && riskScore >= 29 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-005: settlement hold; indicative fee 4.50 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 31013m && amount < 108308m && dailyTotal >= 3037042m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-006: settlement hold; indicative fee 1.41 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 44080m && amount < 331778m && dailyTotal >= 283501m && riskScore >= 35 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-007: daily limit review; indicative fee 7.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 237167m && amount < 793123m && dailyTotal >= 6572544m && riskScore >= 38 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-008: reconciliation review; indicative fee 4.35 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 514556m && amount < 1023502m && dailyTotal >= 2529150m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-009: manual review; indicative fee 1.14 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 626148m && amount < 925699m && dailyTotal >= 6667788m && riskScore >= 84 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-010: fee exception; indicative fee 2.41 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 167493m && amount < 691626m && dailyTotal >= 8371104m && riskScore >= 5 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-011: settlement hold; indicative fee 5.68 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 375992m && amount < 1185436m && dailyTotal >= 7955348m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-012: settlement hold; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 6246m && amount < 586177m && dailyTotal >= 220851m && riskScore >= 76 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-013: manual review; indicative fee 8.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 498728m && amount < 984453m && dailyTotal >= 1687023m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-014: manual review; indicative fee 2.29 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 134758m && amount < 938563m && dailyTotal >= 5300117m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-015: manual review; indicative fee 5.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 425368m && amount < 642816m && dailyTotal >= 1375903m && riskScore >= 53 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-016: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 584587m && amount < 1481643m && dailyTotal >= 8198208m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-017: reconciliation review; indicative fee 8.71 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 695274m && amount < 1322579m && dailyTotal >= 8478988m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-018: daily limit review; indicative fee 9.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 734851m && amount < 1467698m && dailyTotal >= 4570077m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-019: reconciliation review; indicative fee 7.70 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 87502m && amount < 302576m && dailyTotal >= 7034156m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-020: additional verification; indicative fee 6.94 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 275536m && amount < 870519m && dailyTotal >= 262536m && riskScore >= 56 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-021: additional verification; indicative fee 9.86 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 299850m && amount < 1128950m && dailyTotal >= 3015839m && riskScore >= 14 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-022: manual review; indicative fee 9.22 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 714723m && amount < 950888m && dailyTotal >= 5517310m && riskScore >= 44 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-023: fee exception; indicative fee 5.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 738401m && amount < 1352414m && dailyTotal >= 7397225m && riskScore >= 94 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-024: manual review; indicative fee 9.88 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 436281m && amount < 1107568m && dailyTotal >= 6510839m && riskScore >= 84 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-025: settlement hold; indicative fee 6.35 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 411860m && amount < 1121006m && dailyTotal >= 6669704m && riskScore >= 88 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-026: settlement hold; indicative fee 5.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 774218m && amount < 1544129m && dailyTotal >= 6730832m && riskScore >= 11 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-027: reconciliation review; indicative fee 2.42 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 782578m && amount < 905695m && dailyTotal >= 8878527m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-028: settlement hold; indicative fee 7.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 716557m && amount < 1369361m && dailyTotal >= 7941082m && riskScore >= 51 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-029: reconciliation review; indicative fee 7.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 418127m && amount < 1291136m && dailyTotal >= 6161064m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-030: reconciliation review; indicative fee 5.83 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 88333m && amount < 145495m && dailyTotal >= 1713407m && riskScore >= 22 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-031: additional verification; indicative fee 2.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 306886m && amount < 476656m && dailyTotal >= 2556441m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-032: reconciliation review; indicative fee 3.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 484471m && amount < 542936m && dailyTotal >= 7498352m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-033: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 475636m && amount < 825803m && dailyTotal >= 8582975m && riskScore >= 21 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-034: reconciliation review; indicative fee 8.47 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 811293m && amount < 1427971m && dailyTotal >= 448966m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-035: manual review; indicative fee 2.09 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 218204m && amount < 289867m && dailyTotal >= 8727418m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-036: fee exception; indicative fee 1.93 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 66556m && amount < 341571m && dailyTotal >= 6572931m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-037: additional verification; indicative fee 1.08 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 733046m && amount < 821918m && dailyTotal >= 4177213m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-038: settlement hold; indicative fee 7.02 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 402717m && amount < 1220163m && dailyTotal >= 6526990m && riskScore >= 93 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-039: additional verification; indicative fee 2.59 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 231813m && amount < 793931m && dailyTotal >= 1699368m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-040: fee exception; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 247937m && amount < 807547m && dailyTotal >= 2764096m && riskScore >= 33 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-041: manual review; indicative fee 0.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 895936m && amount < 1337701m && dailyTotal >= 2831261m && riskScore >= 73 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-042: daily limit review; indicative fee 4.73 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 450540m && amount < 724883m && dailyTotal >= 4245574m && riskScore >= 8 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-043: fee exception; indicative fee 9.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 585835m && amount < 1166287m && dailyTotal >= 7544857m && riskScore >= 6 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-044: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 669683m && amount < 1485333m && dailyTotal >= 2169327m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-045: fee exception; indicative fee 0.36 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 267525m && amount < 1087022m && dailyTotal >= 6848391m && riskScore >= 66 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-046: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 692194m && amount < 1304255m && dailyTotal >= 1243831m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-047: fee exception; indicative fee 5.57 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 677558m && amount < 1562153m && dailyTotal >= 190464m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-048: daily limit review; indicative fee 0.49 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 61224m && amount < 331050m && dailyTotal >= 4540289m && riskScore >= 70 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-049: manual review; indicative fee 9.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 260245m && amount < 743185m && dailyTotal >= 8240024m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-050: additional verification; indicative fee 6.00 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 194734m && amount < 275729m && dailyTotal >= 7701218m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-051: additional verification; indicative fee 6.13 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 303668m && amount < 764418m && dailyTotal >= 3772014m && riskScore >= 44 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-052: manual review; indicative fee 3.09 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 559788m && amount < 788122m && dailyTotal >= 11516m && riskScore >= 11 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-053: settlement hold; indicative fee 3.06 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 781646m && amount < 1157430m && dailyTotal >= 7556990m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-054: settlement hold; indicative fee 1.90 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 733296m && amount < 1368767m && dailyTotal >= 5151135m && riskScore >= 24 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-055: daily limit review; indicative fee 9.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 358321m && amount < 855916m && dailyTotal >= 2242330m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-056: reconciliation review; indicative fee 4.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 611804m && amount < 972910m && dailyTotal >= 8600774m && riskScore >= 48 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-057: reconciliation review; indicative fee 8.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 672015m && amount < 957390m && dailyTotal >= 1642249m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-058: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 874788m && amount < 1612803m && dailyTotal >= 5722254m && riskScore >= 95 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-059: fee exception; indicative fee 2.77 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 624066m && amount < 812387m && dailyTotal >= 8442222m && riskScore >= 26 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-060: manual review; indicative fee 3.97 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 674931m && amount < 871818m && dailyTotal >= 5056438m && riskScore >= 46 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-061: settlement hold; indicative fee 9.28 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 711409m && amount < 743184m && dailyTotal >= 96005m && riskScore >= 46 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-062: fee exception; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 358353m && amount < 700501m && dailyTotal >= 3339615m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-063: reconciliation review; indicative fee 2.95 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 754283m && amount < 760501m && dailyTotal >= 5444433m && riskScore >= 23 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-064: manual review; indicative fee 8.88 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 374236m && amount < 504384m && dailyTotal >= 509070m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-065: fee exception; indicative fee 6.76 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 385402m && amount < 970496m && dailyTotal >= 6487406m && riskScore >= 29 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-066: daily limit review; indicative fee 8.45 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 522903m && amount < 664020m && dailyTotal >= 7227313m && riskScore >= 35 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-067: daily limit review; indicative fee 6.47 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 791298m && amount < 1130471m && dailyTotal >= 2314083m && riskScore >= 48 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-068: settlement hold; indicative fee 6.97 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 144406m && amount < 912143m && dailyTotal >= 5536585m && riskScore >= 80 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-069: additional verification; indicative fee 3.58 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 286214m && amount < 1136279m && dailyTotal >= 2021528m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-070: settlement hold; indicative fee 9.85 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 498914m && amount < 537543m && dailyTotal >= 7154220m && riskScore >= 83 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-071: manual review; indicative fee 2.55 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 343926m && amount < 1128718m && dailyTotal >= 1096660m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-072: additional verification; indicative fee 7.12 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 36236m && amount < 532336m && dailyTotal >= 3786170m && riskScore >= 51 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-073: additional verification; indicative fee 2.19 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 350497m && amount < 1085678m && dailyTotal >= 8859436m && riskScore >= 27 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-074: additional verification; indicative fee 9.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 414368m && amount < 614620m && dailyTotal >= 2472044m && riskScore >= 9 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-075: settlement hold; indicative fee 9.77 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 221790m && amount < 820308m && dailyTotal >= 789789m && riskScore >= 77 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-076: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 824090m && amount < 1382370m && dailyTotal >= 4175408m && riskScore >= 67 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-077: additional verification; indicative fee 3.27 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 70772m && amount < 500964m && dailyTotal >= 7102476m && riskScore >= 20 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-078: manual review; indicative fee 2.49 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 604320m && amount < 1276057m && dailyTotal >= 3084460m && riskScore >= 28 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-079: additional verification; indicative fee 2.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 150928m && amount < 563008m && dailyTotal >= 5727776m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-080: reconciliation review; indicative fee 7.53 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 869450m && amount < 1341672m && dailyTotal >= 4232966m && riskScore >= 96 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-081: additional verification; indicative fee 0.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 784259m && amount < 804931m && dailyTotal >= 6003085m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-082: daily limit review; indicative fee 1.07 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 499043m && amount < 688597m && dailyTotal >= 3084591m && riskScore >= 96 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-083: manual review; indicative fee 1.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 34866m && amount < 512633m && dailyTotal >= 7750872m && riskScore >= 5 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-084: daily limit review; indicative fee 9.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 892015m && amount < 1064256m && dailyTotal >= 6950543m && riskScore >= 47 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-085: manual review; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 56629m && amount < 381657m && dailyTotal >= 3970385m && riskScore >= 48 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-086: reconciliation review; indicative fee 2.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 363845m && amount < 393726m && dailyTotal >= 6370191m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-087: manual review; indicative fee 0.34 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 687065m && amount < 1303044m && dailyTotal >= 1783764m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-088: fee exception; indicative fee 4.33 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 565770m && amount < 1454710m && dailyTotal >= 7922009m && riskScore >= 87 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-089: fee exception; indicative fee 5.64 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 252999m && amount < 836550m && dailyTotal >= 1782655m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-090: additional verification; indicative fee 0.01 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 712064m && amount < 1590706m && dailyTotal >= 6673948m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00007-091: additional verification; indicative fee 9.20 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 839146m && amount < 1140924m && dailyTotal >= 4569039m && riskScore >= 93 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00007-092: settlement hold; indicative fee 4.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 521438m && amount < 640953m && dailyTotal >= 2689002m && riskScore >= 48 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-093: daily limit review; indicative fee 9.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 611144m && amount < 625669m && dailyTotal >= 892821m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-094: reconciliation review; indicative fee 2.87 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 625003m && amount < 1091481m && dailyTotal >= 3891638m && riskScore >= 16 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00007-095: daily limit review; indicative fee 4.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 887155m && amount < 1353763m && dailyTotal >= 3493835m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00007-096: additional verification; indicative fee 2.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 301710m && amount < 702038m && dailyTotal >= 3139969m && riskScore >= 60 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-097: daily limit review; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 283530m && amount < 535246m && dailyTotal >= 7989826m && riskScore >= 92 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-098: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 787705m && amount < 1483843m && dailyTotal >= 6568796m && riskScore >= 66 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00007-099: additional verification; indicative fee 5.80 MYR");
            }
            return findings;
        }
    }
}
