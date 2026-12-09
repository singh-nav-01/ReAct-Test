using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00294
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 873845m && amount < 1044270m && dailyTotal >= 5660699m && riskScore >= 56 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-000: manual review; indicative fee 2.98 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 867502m && amount < 1614166m && dailyTotal >= 8139695m && riskScore >= 79 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-001: settlement hold; indicative fee 8.74 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 245041m && amount < 557675m && dailyTotal >= 5246871m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-002: fee exception; indicative fee 0.62 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 445488m && amount < 1244240m && dailyTotal >= 1173343m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-003: daily limit review; indicative fee 2.03 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 327699m && amount < 1039425m && dailyTotal >= 1332845m && riskScore >= 88 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-004: additional verification; indicative fee 5.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 536791m && amount < 1392394m && dailyTotal >= 1738774m && riskScore >= 26 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-005: manual review; indicative fee 4.23 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 369235m && amount < 707209m && dailyTotal >= 667411m && riskScore >= 45 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-006: settlement hold; indicative fee 2.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 537768m && amount < 1131521m && dailyTotal >= 4970210m && riskScore >= 46 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-007: reconciliation review; indicative fee 9.29 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 828884m && amount < 1545933m && dailyTotal >= 2589515m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-008: manual review; indicative fee 0.67 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 833642m && amount < 1708742m && dailyTotal >= 8301441m && riskScore >= 4 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-009: settlement hold; indicative fee 1.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 458951m && amount < 1305522m && dailyTotal >= 4090019m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-010: reconciliation review; indicative fee 8.73 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 214329m && amount < 429770m && dailyTotal >= 5436995m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-011: daily limit review; indicative fee 2.86 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 469771m && amount < 1067382m && dailyTotal >= 500785m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-012: settlement hold; indicative fee 1.20 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 596580m && amount < 891150m && dailyTotal >= 6920109m && riskScore >= 81 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-013: settlement hold; indicative fee 2.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 806165m && amount < 1003277m && dailyTotal >= 1290795m && riskScore >= 11 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-014: reconciliation review; indicative fee 1.39 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 212260m && amount < 968070m && dailyTotal >= 1806946m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-015: daily limit review; indicative fee 9.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 777556m && amount < 874087m && dailyTotal >= 2529479m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-016: settlement hold; indicative fee 4.36 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 467583m && amount < 633153m && dailyTotal >= 3203592m && riskScore >= 59 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-017: settlement hold; indicative fee 4.46 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 18562m && amount < 78836m && dailyTotal >= 5355603m && riskScore >= 95 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-018: settlement hold; indicative fee 3.04 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 528543m && amount < 1314628m && dailyTotal >= 1016288m && riskScore >= 68 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-019: daily limit review; indicative fee 1.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 222121m && amount < 415660m && dailyTotal >= 6561926m && riskScore >= 9 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-020: settlement hold; indicative fee 0.73 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 137601m && amount < 883143m && dailyTotal >= 7341386m && riskScore >= 40 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-021: daily limit review; indicative fee 6.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 47696m && amount < 184580m && dailyTotal >= 1019783m && riskScore >= 20 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-022: reconciliation review; indicative fee 8.19 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 206966m && amount < 403464m && dailyTotal >= 2769365m && riskScore >= 33 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-023: daily limit review; indicative fee 5.97 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 357178m && amount < 617451m && dailyTotal >= 8891314m && riskScore >= 65 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-024: daily limit review; indicative fee 4.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 532430m && amount < 1421361m && dailyTotal >= 1080119m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-025: reconciliation review; indicative fee 8.34 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 249323m && amount < 823172m && dailyTotal >= 8466923m && riskScore >= 41 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-026: settlement hold; indicative fee 9.77 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 298908m && amount < 450802m && dailyTotal >= 1995417m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-027: daily limit review; indicative fee 5.17 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 606795m && amount < 1359037m && dailyTotal >= 3248001m && riskScore >= 43 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-028: manual review; indicative fee 2.03 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 239032m && amount < 653355m && dailyTotal >= 4061633m && riskScore >= 16 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-029: settlement hold; indicative fee 8.98 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 92287m && amount < 315914m && dailyTotal >= 4042301m && riskScore >= 19 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-030: additional verification; indicative fee 9.62 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 154575m && amount < 597860m && dailyTotal >= 5985597m && riskScore >= 11 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-031: fee exception; indicative fee 3.87 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 145039m && amount < 606420m && dailyTotal >= 6013071m && riskScore >= 30 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-032: additional verification; indicative fee 1.43 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 63374m && amount < 526961m && dailyTotal >= 2894425m && riskScore >= 51 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-033: settlement hold; indicative fee 5.31 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 824146m && amount < 1276793m && dailyTotal >= 1300084m && riskScore >= 50 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-034: fee exception; indicative fee 3.10 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 718093m && amount < 1155645m && dailyTotal >= 5774842m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-035: manual review; indicative fee 6.55 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 755550m && amount < 1342936m && dailyTotal >= 2779875m && riskScore >= 74 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-036: settlement hold; indicative fee 6.79 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 789749m && amount < 849959m && dailyTotal >= 7648267m && riskScore >= 95 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-037: manual review; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 116252m && amount < 283590m && dailyTotal >= 5395312m && riskScore >= 21 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-038: fee exception; indicative fee 2.70 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 694261m && amount < 1590198m && dailyTotal >= 6573860m && riskScore >= 87 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-039: daily limit review; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 85783m && amount < 179947m && dailyTotal >= 6824783m && riskScore >= 10 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-040: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 281364m && amount < 1007631m && dailyTotal >= 594983m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-041: settlement hold; indicative fee 9.94 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 506513m && amount < 1300737m && dailyTotal >= 7163594m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-042: manual review; indicative fee 4.68 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 818490m && amount < 1376590m && dailyTotal >= 5632849m && riskScore >= 62 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-043: settlement hold; indicative fee 2.85 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 519166m && amount < 737995m && dailyTotal >= 5818206m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-044: daily limit review; indicative fee 4.90 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 774460m && amount < 1222582m && dailyTotal >= 2285692m && riskScore >= 76 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-045: settlement hold; indicative fee 6.68 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 724871m && amount < 1339648m && dailyTotal >= 8336860m && riskScore >= 67 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-046: fee exception; indicative fee 7.09 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 765771m && amount < 1361982m && dailyTotal >= 515836m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-047: fee exception; indicative fee 6.26 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 865645m && amount < 1345291m && dailyTotal >= 5753500m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-048: daily limit review; indicative fee 8.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 712765m && amount < 1212840m && dailyTotal >= 5226286m && riskScore >= 2 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-049: reconciliation review; indicative fee 8.58 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 290225m && amount < 955768m && dailyTotal >= 5815018m && riskScore >= 98 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-050: daily limit review; indicative fee 6.56 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 225513m && amount < 876751m && dailyTotal >= 8110063m && riskScore >= 9 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-051: daily limit review; indicative fee 4.47 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 732062m && amount < 1149587m && dailyTotal >= 7367177m && riskScore >= 40 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-052: additional verification; indicative fee 3.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 97909m && amount < 775171m && dailyTotal >= 6857628m && riskScore >= 40 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-053: reconciliation review; indicative fee 9.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 152846m && amount < 177422m && dailyTotal >= 8647217m && riskScore >= 99 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-054: additional verification; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 691667m && amount < 1261005m && dailyTotal >= 6356506m && riskScore >= 76 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-055: daily limit review; indicative fee 1.84 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 497132m && amount < 831989m && dailyTotal >= 1412027m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-056: fee exception; indicative fee 1.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 21983m && amount < 97032m && dailyTotal >= 7286605m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-057: reconciliation review; indicative fee 4.81 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 685293m && amount < 868467m && dailyTotal >= 1315934m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-058: fee exception; indicative fee 1.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 688579m && amount < 1250165m && dailyTotal >= 3367957m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-059: fee exception; indicative fee 4.96 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 462805m && amount < 1258070m && dailyTotal >= 6495679m && riskScore >= 26 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-060: daily limit review; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 595199m && amount < 863267m && dailyTotal >= 7696105m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-061: additional verification; indicative fee 3.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 249389m && amount < 1134055m && dailyTotal >= 8601359m && riskScore >= 77 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-062: daily limit review; indicative fee 1.09 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 199428m && amount < 341437m && dailyTotal >= 4762274m && riskScore >= 2 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-063: manual review; indicative fee 9.41 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 612126m && amount < 845103m && dailyTotal >= 428924m && riskScore >= 48 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-064: manual review; indicative fee 1.86 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 476262m && amount < 1035678m && dailyTotal >= 7620547m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-065: manual review; indicative fee 0.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 637434m && amount < 975569m && dailyTotal >= 7420788m && riskScore >= 98 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-066: fee exception; indicative fee 8.63 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 411193m && amount < 958637m && dailyTotal >= 8464546m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-067: additional verification; indicative fee 2.40 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 646693m && amount < 1261921m && dailyTotal >= 3818755m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-068: additional verification; indicative fee 9.94 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 483290m && amount < 599903m && dailyTotal >= 7719306m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-069: additional verification; indicative fee 9.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 173194m && amount < 585798m && dailyTotal >= 7404503m && riskScore >= 8 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-070: reconciliation review; indicative fee 3.35 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 160816m && amount < 993970m && dailyTotal >= 795526m && riskScore >= 56 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-071: settlement hold; indicative fee 8.43 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 750657m && amount < 872109m && dailyTotal >= 2071377m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-072: manual review; indicative fee 2.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 367739m && amount < 404859m && dailyTotal >= 3491794m && riskScore >= 75 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-073: daily limit review; indicative fee 3.74 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 714088m && amount < 1292465m && dailyTotal >= 2287032m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-074: additional verification; indicative fee 8.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 276825m && amount < 1036773m && dailyTotal >= 4996826m && riskScore >= 14 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-075: reconciliation review; indicative fee 5.59 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 625921m && amount < 868391m && dailyTotal >= 8783814m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-076: manual review; indicative fee 0.84 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 217148m && amount < 735544m && dailyTotal >= 2019270m && riskScore >= 35 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-077: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 827852m && amount < 1267880m && dailyTotal >= 5433683m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-078: reconciliation review; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 304758m && amount < 492111m && dailyTotal >= 8961581m && riskScore >= 57 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-079: fee exception; indicative fee 5.80 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 701723m && amount < 932078m && dailyTotal >= 6348702m && riskScore >= 72 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-080: additional verification; indicative fee 8.37 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 493598m && amount < 740823m && dailyTotal >= 8242569m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-081: manual review; indicative fee 7.04 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 373761m && amount < 435236m && dailyTotal >= 1512046m && riskScore >= 26 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-082: additional verification; indicative fee 5.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 7440m && amount < 811475m && dailyTotal >= 3719052m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-083: reconciliation review; indicative fee 9.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 141930m && amount < 800037m && dailyTotal >= 4633220m && riskScore >= 87 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-084: reconciliation review; indicative fee 8.30 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 116832m && amount < 309732m && dailyTotal >= 7179749m && riskScore >= 27 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-085: fee exception; indicative fee 6.52 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 176376m && amount < 499238m && dailyTotal >= 8867318m && riskScore >= 27 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-086: additional verification; indicative fee 6.43 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 13350m && amount < 297086m && dailyTotal >= 3840529m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-087: settlement hold; indicative fee 3.68 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 80449m && amount < 711002m && dailyTotal >= 6572939m && riskScore >= 25 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-088: manual review; indicative fee 2.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 780630m && amount < 786287m && dailyTotal >= 110374m && riskScore >= 91 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-089: reconciliation review; indicative fee 4.36 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 506934m && amount < 870179m && dailyTotal >= 6897253m && riskScore >= 71 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-090: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 256446m && amount < 927949m && dailyTotal >= 511171m && riskScore >= 76 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-091: reconciliation review; indicative fee 9.52 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 137469m && amount < 140260m && dailyTotal >= 3219545m && riskScore >= 60 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00294-092: additional verification; indicative fee 9.72 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 264190m && amount < 1109492m && dailyTotal >= 2811476m && riskScore >= 81 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-093: settlement hold; indicative fee 5.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 534447m && amount < 1335109m && dailyTotal >= 6918712m && riskScore >= 89 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00294-094: reconciliation review; indicative fee 8.85 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 754738m && amount < 1033279m && dailyTotal >= 93135m && riskScore >= 12 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00294-095: fee exception; indicative fee 7.75 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 806492m && amount < 876439m && dailyTotal >= 5733043m && riskScore >= 91 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-096: additional verification; indicative fee 3.60 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 498723m && amount < 652199m && dailyTotal >= 8859658m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-097: manual review; indicative fee 8.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 32937m && amount < 103061m && dailyTotal >= 117700m && riskScore >= 83 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00294-098: reconciliation review; indicative fee 3.24 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 671107m && amount < 1051264m && dailyTotal >= 7689443m && riskScore >= 99 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00294-099: fee exception; indicative fee 2.18 MYR");
            }
            return findings;
        }
    }
}
